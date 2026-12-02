# Design: quadro estilo Trello

## Contexto

A motivação está em `proposal.md` e os requisitos em `specs/`. Situação atual:
- `Nota` ↔ `Categoria` é N:N, por uma junção implícita (`Dictionary<string, object>`) na tabela `NotaCategoria (NotaId, CategoriaId)`, sem posição.
- Os títulos são obrigatórios (mínimo de 2 caracteres) e o título da categoria tem índice único.
- `FiltroNotas.Aplicar` monta toda a consulta da listagem e é reutilizado pelos testes em memória (`RepositorioNotaFake`).
- O front-end não usa bibliotecas além de Bootstrap e jQuery Validation, e tudo funciona sem JavaScript.

## Objetivos e não objetivos

**Objetivos**
- Colunas por categoria, ordem manual persistida e movimentação por arrasto (mouse e toque) ou pelo menu "Mover para…".
- Alterar o mínimo do modelo, mantendo a navegação `Nota.Categorias` que serviço, filtro e testes já usam.

**Não objetivos**
- Tempo real entre abas.
- Arrastar na visão "Arquivadas".
- Etiquetas coloridas por categoria.
- Mover uma nota para várias colunas de uma vez.

## Decisões

### 1. Junção explícita com posição, sem trocar a navegação
A tabela `NotaCategoria` passa a ser a entidade `NotaCategoria` (`NotaId`, `CategoriaId`, `Posicao: long`), mapeada com `UsingEntity<NotaCategoria>`. A navegação de mão dupla `Nota.Categorias` / `Categoria.Notas` continua, então `FiltroNotas`, `DefinirCategorias` e os testes não mudam.

Alternativa descartada: expor `Nota.Vinculos` no domínio. Isso refatoraria filtro, DTOs e testes sem ganho de comportamento.

### 2. Posição "no fim" sem consulta: ticks
Um vínculo novo nasce com `Posicao = DateTime.UtcNow.Ticks`, atribuído no construtor da junção (o EF usa esse construtor ao materializar o vínculo da navegação). O mesmo vale para `Categoria.Posicao`, na criação, e `Nota.PosicaoSemCategoria`, na criação e ao ir para "Sem categoria".

Reordenar regrava a coluna com 0..n-1. Como esses índices são sempre menores que qualquer valor em ticks, um item novo entra no fim sem calcular `max + 1` e sem disputa entre requisições.

Alternativa descartada: `max + 1`, que precisa de consulta extra e pode colidir.

### 3. Mover = regra no domínio + ordem no repositório, num commit só
- `Nota.MoverEntreCategorias(Categoria? origem, Categoria? destino)` devolve uma lista de erros. Ela recusa quando:
  - a nota não está na origem;
  - o destino é "Sem categoria", mas sobraria outra categoria.
- Se a nota já estiver no destino, só sai da origem.
- `IRepositorioNota.DefinirOrdemAsync(Guid? categoriaId, IReadOnlyList<Guid> notaIds)` grava as posições:
  - **numa categoria:** carrega os vínculos da coluna e usa também `Set<NotaCategoria>().Local`, para incluir o vínculo recém-criado e ainda não salvo;
  - **em "Sem categoria":** atualiza `PosicaoSemCategoria` das notas.
- `ServicoNota.MoverAsync` chama os dois e faz um único `CommitAsync`.
- O cliente envia a ordem completa da coluna de destino, o que torna a operação idempotente. Sem ordem (menu "Mover para…"), a nota fica no fim.

### 4. Consulta do quadro
`ServicoNota.SelecionarQuadroAsync(FiltroNotas)` devolve `QuadroDto(List<ColunaDto>)`:
1. Busca as notas com o filtro de sempre.
2. Busca as posições com `IRepositorioNota.SelecionarPosicoesAsync(notaIds)`.
3. Busca as categorias ordenadas por `Posicao`.
4. Agrupa em memória: cada categoria com suas notas; "Sem categoria" com as notas sem vínculo.

Na ordenação `Manual` (o novo padrão do quadro), cada coluna ordena por posição e desempata pela data. Nas outras ordenações, cada coluna mantém a ordem que veio do filtro. `?categoria=` limita as colunas à escolhida.

### 5. Título opcional e índice filtrado
- **Nota:** válida com título ou descrição.
- **Categoria:** título opcional. O índice único passa a ser `HasFilter("[Titulo] <> ''")`, e o serviço só verifica duplicidade quando há título.
- **Exibição:** extensões na Web (`NomeExibicao` e `TituloExibicao`) mostram "Sem nome" e "Sem título", ou o início da descrição.

### 6. SortableJS com fallback de ponteiro
SortableJS 1.15.6 (licença MIT), servida localmente em `wwwroot/lib/sortablejs/`. Configuração:
- `forceFallback: true`: arrasto igual no mouse e no toque, com fantasma estilizável e sem conflito com o link que cobre o cartão;
- `fallbackTolerance: 4` e `delayOnTouchOnly` com `delay: 180`;
- `group: 'notas'`.

Ajustes:
- Fora da ordem manual, ou com busca ativa, usa `sort: false`: dá para mover entre colunas, mas não reordenar dentro da coluna.
- As colunas são ordenáveis por uma alça no cabeçalho. "Sem categoria" fica fora do contêiner ordenável.
- Depois de cada movimentação bem-sucedida, o quadro é **recarregado em segundo plano** (`fetch` da própria URL e troca do HTML de `[data-quadro]`). Assim, contadores, etiquetas de outras categorias e duplicatas ficam corretos sem replicar regras no cliente. Em caso de erro, o cartão volta ao lugar e aparece o aviso de erro.
- O token antiforgery vai numa `<meta>` do layout e no header `RequestVerificationToken`.

### 7. Sem JavaScript continua funcionando
- "+ Adicionar nota", "+ Adicionar coluna" e o nome da coluna são formulários comuns, com `urlRetorno` local, no padrão de `_BotaoArquivamento`.
- "Mover para…" fica num `<details>` com `<select>` e envia para `POST /notas/mover-para/{id}`.
- Os menus usam `<details>`, não dropdown do Bootstrap, para abrir sem JavaScript.

### 8. Barra lateral
Grupos com títulos claros:
- Quadro e Arquivadas;
- Colunas: categorias com contador, "Sem categoria" e "+ Nova coluna";
- Gerenciar.

Cada item tem ícone e rótulo. Recolhida no desktop, a barra vira uma faixa de 4,5rem só com ícones (com `title` e `aria-label`). A classe e o `localStorage` continuam os mesmos.

## Riscos e trocas

- **[Risco]** O EF pode não usar o construtor da junção ao criar o vínculo. → Mitigação: um teste de integração confere que a nota nova fica por último. Se falhar, atribuir a posição no repositório usando `ChangeTracker` (vínculos `Added`).
- **[Troca]** Recarregar o quadro depois de mover custa uma requisição. → Compensa pela simplicidade e pela consistência.
- **[Risco]** Arrastar no toque pode competir com a rolagem horizontal. → Mitigação: atraso de 180 ms só no toque, `scroll-snap` e rolagem automática do Sortable nas bordas.
- **[Risco]** Com busca ativa, a ordem enviada tem só os cartões visíveis, e os ocultos podem empatar nas posições. → Mitigação: reordenar dentro da coluna fica desativado com busca ativa; mover entre colunas sem ordem põe a nota no fim.

## Plano de migração

A migration `AdicionaOrganizacaoDoQuadro`:
- adiciona as colunas com valor padrão 0;
- preenche as posições com `ROW_NUMBER()`: notas por prioridade e data dentro de cada categoria, e categorias por título;
- troca o índice único pelo filtrado.

O `Down` desfaz tudo, mas falha se houver categorias sem título duplicadas, o que é esperado.
