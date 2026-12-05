# RechKeeper — TDD (Technical Design Document)

> Documento vivo. Registra as decisões técnicas e o desenho da solução.
> Requisitos de produto, regras de negócio (RNxx) e funcionalidades (RFxx) ficam em [prd.md](prd.md).
> Última atualização: 05/12/2026: solução, projetos, namespaces e `DbContext` renomeados de NoteKeeper para RechKeeper (o banco `NoteKeeperDb` mantém o nome) e refinamento visual (cores mais suaves, mural centralizado, header em abas, atalho N, progresso da lista); antes, 03/12/2026: arrastar cartões (ordem manual de notas e categorias, migration `AdicionaOrdemManual`); antes, usabilidade ("Desfazer", mural atualizado no lugar, notas fixadas com a migration `AdicionaNotaFixada`, linha de categorias, prévia no cartão de categoria); antes, categorias com cor e edição em modal.

---

## 1. Decisões técnicas

| Tema | Decisão |
|---|---|
| Plataforma | .NET 10 (LTS) / C# |
| Tipo de aplicação | ASP.NET Core MVC (Razor Views) |
| Persistência | SQL Server + Entity Framework Core (Code First, migrations) |
| Arquitetura | Clean Architecture |
| UI | Bootstrap 5 + Bootstrap Icons 1.13.1; fonte Instrument Sans (variável, OFL). Tudo servido localmente em `wwwroot/lib`, sem CDN |
| Testes | MSTest (unitários de domínio e aplicação; integração da infraestrutura com SQL Server) |
| Autenticação | Nenhuma no MVP |
| Identificadores | `Guid`, gerado na aplicação |
| Exclusão | Física |

---

## 2. Modelo de domínio

### 2.1 Entidades

#### Nota

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | Até 100 caracteres; vazio permitido se houver descrição ou itens (RN01, RN02) |
| `Descricao` | `string?` | Opcional, até 1000 caracteres (RN02) |
| `Prioridade` | `Prioridade` (enum) | Obrigatório: `Baixa`, `Media`, `Alta` |
| `Cor` | `Cor` (enum) | Padrão `Padrao` (RF15) |
| `Itens` | `IReadOnlyCollection<ItemChecklist>` | Até 50 itens; ordem em `ItemChecklist.Ordem` (RF16, RN10) |
| `Arquivada` | `bool` | Padrão `false` (RN08) |
| `Posicao` | `int` | Ordem "Personalizada" (RF18): menor vem antes; padrão `0`, e no empate a mais recente vem primeiro, então notas novas entram no topo. `DefinirPosicao` não muda `DataAtualizacao` |
| `Fixada` | `bool` | Padrão `false`; `DefinirFixacao` recusa nota arquivada, e arquivar desafixa (RN12, RF17) |
| `DataCriacao` | `DateTime` | Definida na criação, imutável (RN09) |
| `DataAtualizacao` | `DateTime?` | Atualizada a cada edição (RN09) |
| `Categorias` | `List<Categoria>` | N:N pela junção `NotaCategoria`, sem repetir (RN05); `Atualizar` sem categorias mantém as atuais |

`Validar()` recusa a nota sem título, sem descrição e sem itens com `MensagemTituloOuDescricao`, a cor fora do enum, mais de 50 itens e itens com mais de 200 caracteres.

`DefinirCor(Cor)` troca a cor; `AlternarItem(Guid)` marca ou desmarca um item e devolve `false` se ele não for da nota. `Atualizar(...)` recebe a lista inteira como `DadosItemChecklist(Guid? Id, string? Texto, bool Concluido)`: itens com o `Id` de um item existente são atualizados no lugar (mesmo registro), os demais são criados, os ausentes são removidos e os sem texto, ignorados.

#### `ItemChecklist`

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Texto` | `string` | Até 200 caracteres |
| `Concluido` | `bool` | Marcação do item |
| `Ordem` | `int` | Posição na lista, a partir de 0 |

O item só existe dentro da nota: não tem repositório próprio.

#### Enum `Cor`

```csharp
public enum Cor { Padrao, Vermelho, Laranja, Amarelo, Verde, Turquesa, Azul, AzulEscuro, Roxo, Rosa, Marrom, Cinza }
```

Os tons ficam no CSS (`.cor-*` define `--cor-nota`); todos são escuros, para o texto claro manter contraste AA.

#### Enum `Prioridade`

```csharp
public enum Prioridade { Baixa = 0, Media = 1, Alta = 2 }
```

O valor numérico permite ordenar diretamente (Alta → Baixa).

#### Enum `OrdenacaoNotas` e `FiltroNotas`

```csharp
public enum OrdenacaoNotas { Prioridade = 0, MaisRecentes = 1, MaisAntigas = 2, Personalizada = 3 }
```

`FiltroNotas` (record no domínio) reúne os critérios da listagem: `Arquivadas`, `CategoriaId` (RF10), `Busca` (título, descrição e itens da lista) e `Ordenacao`. O método `Aplicar(IQueryable<Nota>)` monta a consulta uma única vez:

- no repositório EF Core, é traduzido para SQL (`LIKE` parametrizado para a busca, `ORDER BY`);
- nos testes, roda em memória sobre os repositórios simulados.

Assim as regras de listagem (RF10, RF12, RF13) ficam num só lugar e são testadas nos dois cenários.

### 2.2 Categoria

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | De 2 a 50 caracteres, sem espaços nas pontas (RN03); único sem diferenciar maiúsculas/minúsculas (RN04, verificado no `ServicoCategoria`) |
| `Cor` | `Cor` (enum) | A mesma paleta das notas; padrão `Padrao` |
| `Posicao` | `int` | Ordem arrastada (RF18); no empate, o nome. Categorias novas recebem a maior posição + 1 (entram no fim) |
| `DataCriacao` | `DateTime` | Definida na criação |
| `Notas` | `List<Nota>` | Navegação inversa da N:N; o vínculo é definido pela nota |

As categorias existiram no MVP, saíram na entrega final (migration `RemoveCategorias`) e voltaram em 03/12/2026 com a cor (migration `AdicionaCategoriasComCor`). `IRepositorioCategoria` acrescenta `ExisteComTituloAsync`, `SelecionarPorIdsAsync`, `ContarNotasAtivasPorCategoriaAsync` (só notas não arquivadas) e `SelecionarNotasRecentesPorCategoriaAsync` (as notas ativas mais recentes de cada categoria, como `ResumoNota`, para a prévia do cartão; o `CategoriaDto` traz até 3 em `NotasRecentes`). O `ServicoNota` recebe os ids escolhidos e busca as categorias pelo repositório; ids que não existem são ignorados.

---

## 3. Estrutura da solução (Clean Architecture)

```
RechKeeper.slnx
src/
├── RechKeeper.Dominio/            # Entidades, enum Prioridade, interfaces de repositório, regras de negócio
├── RechKeeper.Aplicacao/          # Serviços / casos de uso, DTOs, validações
├── RechKeeper.Infraestrutura/     # EF Core: DbContext, mapeamentos, migrations, repositórios
└── RechKeeper.WebApp/             # ASP.NET Core MVC: Controllers, ViewModels, Views, DI
tests/
├── RechKeeper.Dominio.Testes/          # MSTest
├── RechKeeper.Aplicacao.Testes/        # MSTest (repositórios simulados)
└── RechKeeper.Infraestrutura.Testes/   # MSTest (integração com SQL Server real)
```

**Dependências entre camadas:**

```
WebApp ──► Aplicacao ──► Dominio
   │                        ▲
   └──► Infraestrutura ─────┘
```

- `Dominio` não depende de nenhum outro projeto nem de pacotes de infraestrutura.
- `Infraestrutura` implementa as interfaces de repositório do `Dominio`.
- `WebApp` faz o registro de DI (composition root) e só conversa com `Aplicacao`.
  Exceção consciente: as Views e ViewModels usam os tipos simples do domínio `Prioridade`, `OrdenacaoNotas` e `FiltroNotas`
  (enums e um record sem comportamento de persistência), para não duplicar esses tipos em DTOs.

---

## 4. Persistência

- `RechKeeperDbContext` com `DbSet<Nota>` e `DbSet<Categoria>`.
- Configurações com `IEntityTypeConfiguration<T>`:
  - `Titulo` com `HasMaxLength` e `IsRequired` (texto vazio quando não há título).
  - `Prioridade` e `Cor` guardadas como `int`.
  - Itens da lista com `OwnsMany` na tabela `ItensChecklist` (chave `Id`, FK `NotaId` com exclusão em cascata), carregados junto com a nota.
  - Categorias da nota pela junção `NotaCategoria` (chave composta `NotaId` + `CategoriaId`, as duas FKs em cascata): excluir uma nota ou uma categoria apaga só os vínculos (RN07). O repositório de notas sempre inclui as categorias (`Include` + `AsSplitQuery`).
- Migrations: `AdicionaCategorias` e `AdicionaNotas` (MVP), `RemoveCategorias` (entrega final), que apaga as tabelas de categorias, `AdicionaCorEListaDeTarefas`, que cria a coluna `Cor` e a tabela `ItensChecklist`, e `AdicionaCategoriasComCor`, que recria `Categorias` (com `Cor`) e `NotaCategoria`.
- Connection string em `appsettings.json` (LocalDB em desenvolvimento) e segredos via User Secrets, se necessário.
- Migrations aplicadas por `dotnet ef database update` (ou automaticamente em Development).

---

## 5. Validação

- **Domínio:** a entidade valida as próprias invariantes (método `Validar()` retornando a lista de erros).
- **Aplicação:** os serviços aplicam as validações do domínio e confirmam ou desfazem a unidade de trabalho.
- **WebApp:** Data Annotations nos ViewModels para validação no cliente (jQuery Validation, que já vem no template).

---

## 6. Rotas e UI

| Tela | Rota |
|---|---|
| Lista de notas (ordenação, filtro) | `/notas?categoria={id}&ordenacao=…` |
| Notas arquivadas | `/notas/arquivadas` (aceita os mesmos filtros) |
| Categorias | `/categorias` (mural e caixa de criação) |
| Cadastrar / Editar categoria | `/categorias/cadastrar`, `/categorias/editar/{id}` (modal, ou página sem JavaScript) |
| Confirmar exclusão de categoria | `/categorias/excluir/{id}` |
| Trocar a cor da categoria (POST) | `/categorias/cor/{id}` |
| Cadastrar / Editar nota | `/notas/cadastrar`, `/notas/editar/{id}` |
| Detalhes da nota | `/notas/detalhes/{id}` |
| Confirmar exclusão de nota | `/notas/excluir/{id}` |
| Arquivar / desarquivar (POST) | `/notas/arquivar/{id}`, `/notas/desarquivar/{id}` |
| Fixar / desafixar (POST) | `/notas/fixar/{id}`, `/notas/desafixar/{id}` |
| Reordenar (POST, só com JavaScript) | `/notas/reordenar`, `/categorias/reordenar` (campo `ids` repetido, na ordem nova; `204`) |
| Trocar a cor (POST) | `/notas/cor/{id}` |
| Marcar / desmarcar item (POST) | `/notas/alternar-item/{id}/{itemId}` |
| Página de erro | `/erro` (exceção não tratada) e `/erro/{codigo}` (re-execução de 404, 400, 405...) |

- Todas as ações que alteram dados são `POST` com token antiforgery (`[ValidateAntiForgeryToken]`).
- Arquivar/desarquivar e cadastrar nota recebem `urlRetorno`, aceita apenas se for local (`Url.IsLocalUrl` + `LocalRedirect`), para voltar à página de origem com os filtros sem abrir brecha de *open redirect*.
- `UseStatusCodePagesWithReExecute("/erro/{0}")` mostra a página amigável mantendo o código HTTP original. Em produção, `UseExceptionHandler("/erro")` trata exceções (em Development fica a página de exceção do ASP.NET).
- Sem barra lateral nem busca: o header (`_Layout`) é uma linha só, centralizada (`BarraSuperiorViewComponent`): a marca e as seções Notas, Categorias e Arquivadas em abas `.chip` sem moldura e de cantos quase retos, só a atual preenchida (`aria-current="page"`; no celular, abaixo de 576px, só ícones com `aria-label`).
- Mural centralizado: a view põe `--cartoes` (o maior número de cartões entre "Fixadas" e "Outras", ou de categorias) no `data-mural`, e o `.mural` limita a largura a essas colunas (nunca menos que a caixa de criação, 37,5rem); filtro, quantidade e ordenação ficam alinhados aos cartões. Cores de cartão em tons pouco saturados (`--cor-nota`) com uma versão viva (`--cor-ponto`) para a marquinha das categorias. O `html` não reserva mais a faixa da barra de rolagem (`scrollbar-gutter`): o `site.js` mede a largura da barra em `--barra-rolagem`, e o modal a usa como margem quando trava a rolagem. Atalho N (`aria-keyshortcuts`) para a caixa de criação; progresso da lista no cartão (`data-progresso-lista`); o editor de lista do modal (`data-lista-modal`) fica escondido até "Adicionar lista" quando a nota não tem itens.
- Acima do mural, só a quantidade e a ordenação (formulário próprio), e só quando há notas. O filtro ainda aceita `?busca=`, mas a interface não tem campo de busca.
- Clicar no cartão abre a edição em modal (`_ModalEdicao`, num `<dialog>` criado pelo `site.js`). O link do título (`data-abrir-edicao`) aponta para `/notas/editar/{id}?urlRetorno=…` e cobre o cartão inteiro com `::after`; o botão de arquivar fica por cima. O script pede essa URL com `X-Requested-With: fetch`, e o controller devolve só o trecho do formulário (`404` se a nota não existe). O envio também é em segundo plano. Ao salvar, o controller responde `204`, o modal fecha e o mural é atualizado no lugar (ver "Mural atualizado no lugar"), sem aviso, com o foco de volta no cartão. Com erro, devolve o trecho com status `422` e as mensagens, e o modal continua aberto. Fechar (Esc, clique fora, Cancelar) compara o formulário com o estado de quando abriu e pergunta antes de descartar. Se o carregamento ou o envio falhar, e sem JavaScript, vale a página de edição: salvar ou cancelar volta para a `urlRetorno`, aceita só se for local; sem ela, volta para `/notas`. Ctrl+clique abre a página de edição em outra aba. O modal tem o botão "Excluir" (`data-excluir`), que fecha o modal e exclui com "Desfazer"; sem JavaScript, leva à confirmação.
- Cor e itens no cartão (`_MenuCor`, `_ListaCartao`): formulários `POST` comuns, que funcionam sem JavaScript (a paleta usa `<details>`). Com JavaScript, `site.js` envia em segundo plano com o cabeçalho `X-Requested-With: fetch`; o controller responde `204` e o cartão muda no lugar, sem recarregar nem perder a rolagem. Se o envio falhar, o formulário vai do jeito normal. As caixas dos itens e a paleta ficam acima do link que cobre o cartão; o texto do item abre a edição.
- Mural atualizado no lugar: `_Listagem` e `Categorias/Index` marcam o trecho trocável com `data-mural` (linha de categorias, quantidade, seções e cartões; a caixa de criação fica fora). Depois de salvar no modal, fixar, arquivar ou excluir, `atualizarMural()` pede a mesma URL em segundo plano, troca só esse trecho, reaplica a alvenaria e a ordenação automática, e copia a classe da página (`somente-criar`). Se falhar, recarrega a página.
- "Desfazer" (RN06, RN07, RF13): arquivar/desarquivar (`form[data-desfazer]` no cartão) e excluir (`a[data-excluir]` no modal e no cartão de categoria) escondem o cartão (`hidden`, pelo `data-id`) e mostram um aviso com "Desfazer" por 6 s. Só ao fim do tempo, ao fechar o aviso, numa nova ação ou ao sair da página (`pagehide`, com `fetch` `keepalive`) o `POST` vai ao servidor, com o token antifalsificação do formulário da página e `X-Requested-With: fetch`; o controller responde `204` sem `TempData`. Se o envio falhar, o cartão volta e aparece um aviso de erro. Sem o cartão na página (detalhes) ou sem JavaScript, valem a página de confirmação e o aviso do servidor.
- Fixar (RF17): `POST /notas/fixar/{id}` e `/notas/desafixar/{id}` pelo alfinete de `_Cartao` (`data-acao-rapida="fixar"`); o mural é atualizado em seguida. `_Listagem` separa as notas com `Fixada` na seção "Fixadas" e as demais em "Outras", mantendo a ordenação do filtro em cada uma; em "Arquivadas" não há alfinete.
- Arrastar (RF18): os murais ordenáveis têm `data-ordenavel` (a URL de reordenar) e `data-personalizada`. No `site.js`, o mouse começa a arrastar depois de 6px; o toque, depois de segurar 350 ms parado (mover antes disso rola a página). Um clone do cartão (`.cartao-fantasma`, `position: fixed`) segue o ponteiro, o cartão original fica como marcador (`.arrastando`) e muda de lugar no DOM ao passar sobre outro cartão do mesmo mural, com animação FLIP de 160 ms e uma pausa de 170 ms entre trocas. Ao soltar, se a ordem mudou, os ids do mural vão para o servidor; fora da ordem "Personalizada", a URL passa a `ordenacao=Personalizada` e o mural é atualizado. O clique de soltar não abre o modal. Teclado: Alt+←/↑ e Alt+→/↓ movem o cartão focado. `OrdemManual.Reordenar` (domínio) troca os cartões enviados só entre as posições que eles já ocupavam, e os serviços renumeram todos de 0 a N-1; assim, murais filtrados e as seções "Fixadas"/"Outras" não bagunçam o resto.
- Marca (`_Layout`, `.marca`): `.marca-simbolo` reproduz o favicon em HTML/CSS (quadrado `--acao`, raio proporcional ao do SVG, "R" em `--acao-texto`), seguido de `.marca-nome`, "RechKeeper" numa palavra só, peso 700, inclinada com `skewX(-9deg)` (a fonte local não tem itálico, e o skew é mais suave que o itálico sintético); o link tem `aria-label`. O nome no rodapé usa o mesmo estilo. No celular, só o símbolo.
- Rodapé (`_Layout`, `.rodape-site`): símbolo em miniatura, "RechKeeper, por Anthoni da Luz", o trabalho do curso (Academia do Programador, Desenvolvimento Agêntico) e o ano atual. Os trechos são separados por "–" numa linha só; abaixo de 992px, cada trecho vai para uma linha própria, sem traço solto. O link "Academia do Programador" (`a[data-abrir-imagem]`) aponta para `/img/academia-do-programador.png`; o `site.js` abre a imagem num `<dialog class="modal-imagem">` de tela inteira e transparente: a imagem sozinha no centro (cantos arredondados, sombra), a legenda e a dica "Esc ou clique fora para fechar" embaixo, o X redondo no canto e o fundo escurecido com desfoque leve. A janela só abre depois de a imagem carregar (sem saltos); entra e sai com um esmaecer curto (desligado com `prefers-reduced-motion`), trava a rolagem da página e devolve o foco ao link. Clicar na imagem não fecha; fora dela, fecha. Sem a imagem, mostra "A imagem ainda não foi adicionada.". Sem JavaScript ou com Ctrl+clique, o link abre a imagem direto. O `<body>` é uma coluna flexível de altura mínima 100vh e o `<main>` cresce, então o rodapé fica no fim da tela mesmo com pouco conteúdo. No celular, os três trechos ficam em linhas separadas, e a altura do mural vazio desconta o rodapé maior.
- Sem piscar ao carregar: um `<script>` no `<head>` põe a classe `js` no `<html>`, e o CSS já desenha a caixa de criação fechada até o `site.js` marcá-la (`data-com-script`).
- Avisos: criar e editar não gravam `TempData` (RN13). O aviso com "Desfazer" é criado pelo `site.js` no mesmo contêiner `.notificacoes` dos avisos do servidor.
- Editor da lista (`_EditorLista`, no formulário e na caixa de criação): campos `Itens[i].Id`, `Itens[i].Texto` e `Itens[i].Concluido`; o JavaScript refaz os índices a cada mudança. A última linha fica sempre vazia; escrever nela cria o item. Sem JavaScript, dá para incluir um item por vez.
- Favicon: `wwwroot/favicon.svg` (R escuro sobre roxo), com `favicon.ico` (16, 32 e 48 px) para navegadores antigos.
- Quadro de cartões em alvenaria (`_Listagem`, usado por Notas e Arquivadas): sem JavaScript é um CSS Grid simples; com JavaScript (`site.js`) usa linhas de 1px e cada cartão recebe `grid-row-end: span N` pela própria altura (recalculado com `ResizeObserver`). A ordem do HTML continua sendo a da ordenação, lida por linha. Nota sem título mostra o início da descrição no lugar do título.
- `/` redireciona para `/notas`. A caixa "Criar uma nota…" envia para `POST /notas/cadastrar`; sem JavaScript ela fica sempre aberta.

Classes CSS da prioridade (bolinha colorida + rótulo): **Alta** → `prioridade-alta` (vermelho), **Média** → `prioridade-media` (azul), **Baixa** → `prioridade-baixa` (verde). A escolha de prioridade (`_EscolhaPrioridade`) usa rádios com uma bolinha por opção.

O visual usa tokens em `wwwroot/css/site.css`, em tema escuro: fundo `#1e1f22`, superfície `#28292d`, texto `#e8eaed` e ação em roxo `#c58af9`, com texto `#202124` por cima. O `<html>` tem `data-bs-theme="dark"` para os controles do Bootstrap seguirem o tema. Os raios seguem a função: 16px na caixa de criação (o único elemento com sombra), 10px nos cartões e 8px nos controles. Movimento só como resposta a uma ação (abrir a caixa, avisos), desligado com `prefers-reduced-motion`. Contraste de texto AA (mínimo 4,5:1).

---

## 7. Testes

- **Domínio:** validações (título ou descrição, tamanhos, prioridade; nome e cor da categoria); arquivamento; fixação (só nota ativa; arquivar desafixa); categorias da nota sem repetir; `FiltroNotas` em memória, inclusive por categoria.
- **Aplicação:** cadastro, edição, exclusão, arquivamento, busca e ordenação com repositórios simulados; `ServicoCategoria` (nome único sem diferenciar maiúsculas, cor, contagem só de notas ativas, notas recentes), fixar/desafixar e categorias escolhidas na nota.
- **Infraestrutura (integração):** cada execução cria um banco `RechKeeperTestes_{guid}` no LocalDB aplicando as migrations reais e o apaga no final. Cobre a tradução do `FiltroNotas` para SQL, a edição, a exclusão, a nota só com descrição, a cor e os itens da lista (inclusão, alteração, remoção, busca e exclusão em cascata) e as categorias (nome único, contagem, notas recentes, filtro em SQL, troca de vínculos e exclusão da categoria mantendo as notas) e a fixação. Os testes rodam sem paralelismo e são marcados com `[TestCategory("Integracao")]`; outro servidor pode ser usado pela variável `RECHKEEPER_TESTES_SQLSERVER`.

---

## 8. Roadmap técnico

| Fase | Entregas técnicas |
|---|---|
| **0. Setup** | `NoteKeeper.slnx` e projetos, referências entre camadas, EF Core + SQL Server, layout Bootstrap |
| **1. Categorias** | Entidade, mapeamento, migration, CRUD, testes |
| **2. Notas** | Entidade, enum, relação N:N, CRUD com seleção de categorias, testes |
| **3. Organização** | Consultas de filtro, busca e ordenação |
| **4. Arquivamento** | Ações de arquivar/desarquivar, rota de arquivadas |
| **5. Polimento** | Páginas de erro, página inicial com resumo, menu ativo, ícones locais, testes de integração, README |

Todas as fases estão concluídas. Cada fase foi desenvolvida numa branch `feature/fase-N-<nome>` e integrada no `main` com merge `--no-ff`.

Pós-MVP:

- OpenSpec para desenvolvimento orientado a especificações (branch `feature/openspec-setup`);
- interface estilo Google Keep em tema escuro, com header numa linha no lugar da barra lateral, nota só com descrição, cores novas de prioridade e remoção das categorias (branch `feature/entrega-final`, change OpenSpec `entrega-final`), a entrega final do projeto, que também renomeia a aplicação para RechKeeper (os nomes técnicos, como a solução `NoteKeeper.slnx`, os namespaces e o banco `NoteKeeperDb`, continuaram até a renomeação técnica de 05/12/2026).

- edição da nota em modal (branch `feature/edicao-em-modal`, change OpenSpec `edicao-em-modal`);
- categorias de volta, com cor e tela no estilo da de Notas (branch `feature/categorias`, change OpenSpec `categorias`);
- acabamento final, a última feature do projeto: renomeação técnica para RechKeeper (solução `RechKeeper.slnx`, projetos e namespaces `RechKeeper.*`, `RechKeeperDbContext`; o banco continua `NoteKeeperDb` para preservar os dados, e as migrations não mudam de identificador, então nada é reaplicado), e o refinamento visual e de uso (cores mais suaves, mural centralizado, header em abas, textos unificados, atalho N, progresso da lista, "Adicionar lista" no modal) (branch `feature/acabamento-final`, change OpenSpec `acabamento-final`).

Próximo: autenticação com ASP.NET Identity.

---

## 9. Questões resolvidas

- [x] Versão do .NET: **.NET 10 LTS**.
- [x] Tipo de identificador: **`Guid`**, gerado na aplicação.
