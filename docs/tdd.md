# NoteKeeper — TDD (Technical Design Document)

> Documento vivo. Registra as decisões técnicas e o desenho da solução.
> Requisitos de produto, regras de negócio (RNxx) e funcionalidades (RFxx) ficam em [prd.md](prd.md).
> Última atualização: 02/12/2026: quadro estilo Trello (junção explícita com posição, rotas JSON, SortableJS).

---

## 1. Decisões técnicas

| Tema | Decisão |
|---|---|
| Plataforma | .NET 10 (LTS) / C# |
| Tipo de aplicação | ASP.NET Core MVC (Razor Views) |
| Persistência | SQL Server + Entity Framework Core (Code First, migrations) |
| Arquitetura | Clean Architecture |
| UI | Bootstrap 5 + Bootstrap Icons 1.13.1; fonte Instrument Sans (variável, OFL); SortableJS 1.15.6 (MIT) para arrastar e soltar. Tudo servido localmente em `wwwroot/lib`, sem CDN |
| Testes | MSTest (unitários de domínio e aplicação; integração da infraestrutura com SQL Server) |
| Autenticação | Nenhuma no MVP |
| Identificadores | `Guid`, gerado na aplicação |
| Exclusão | Física (nota); desvinculação em cascata (categoria) |

---

## 2. Modelo de domínio

### 2.1 Entidades

#### Nota

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | Até 100 caracteres; vazio permitido se houver descrição (RN01, RN02) |
| `Descricao` | `string?` | Opcional, até 1000 caracteres (RN02) |
| `Prioridade` | `Prioridade` (enum) | Obrigatório: `Baixa`, `Media`, `Alta` |
| `Arquivada` | `bool` | Padrão `false` (RN08) |
| `DataCriacao` | `DateTime` | Definida na criação, imutável (RN09) |
| `DataAtualizacao` | `DateTime?` | Atualizada a cada edição (RN09) |
| `Categorias` | `List<Categoria>` | 0..N, sem repetição (RN05) |
| `PosicaoSemCategoria` | `long` | Ordem na coluna "Sem categoria" (RN11) |

`Validar()` recusa a nota sem título e sem descrição com `MensagemTituloOuDescricao`. `MoverEntreCategorias(origem, destino)` troca o vínculo da coluna de origem pelo da de destino (RN12); `null` representa "Sem categoria".

#### Categoria

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | Até 50 caracteres; vazio (`""`) é "Sem nome". **Único** entre os preenchidos, sem diferenciar maiúsculas/minúsculas (RN03, RN04) |
| `Posicao` | `long` | Ordem da coluna no quadro (RN11) |
| `Notas` | `List<Nota>` | 0..N |

#### Posições

As posições são `long`. Um item novo recebe `DateTime.UtcNow.Ticks` e, por isso, entra no fim sem consultar o banco. Ao reordenar, a coluna inteira é regravada com `0..N-1`, que continua menor que qualquer tick (RN11).

#### Enum `Prioridade`

```csharp
public enum Prioridade { Baixa = 0, Media = 1, Alta = 2 }
```

O valor numérico permite ordenar diretamente (Alta → Baixa).

#### Enum `OrdenacaoNotas` e `FiltroNotas`

```csharp
public enum OrdenacaoNotas { Prioridade = 0, MaisRecentes = 1, MaisAntigas = 2, Manual = 3 }
```

`Manual` é o padrão do quadro. No `FiltroNotas` ela ordena por data de criação; a ordem por coluna é montada em `ServicoNota.SelecionarQuadroAsync` com as posições da junção.

`FiltroNotas` (record no domínio) reúne os critérios da listagem: `Arquivadas`, `CategoriaId`, `SemCategoria`, `Busca` e `Ordenacao`. O método `Aplicar(IQueryable<Nota>)` monta a consulta uma única vez:

- no repositório EF Core, é traduzido para SQL (`EXISTS` para categoria, `LIKE` parametrizado para a busca, `ORDER BY`);
- nos testes, roda em memória sobre os repositórios simulados.

Assim as regras de filtro (RF10–RF13) ficam num só lugar e são testadas nos dois cenários.

### 2.2 Relacionamento

```
Nota  N ─────── N  Categoria
        (NotaCategoria)
```

- Tabela de junção explícita `NotaCategoria (NotaId, CategoriaId, Posicao)`, mapeada com `UsingEntity<NotaCategoria>`: as navegações `Nota.Categorias` e `Categoria.Notas` continuam diretas, e `Posicao` guarda a ordem da nota em cada coluna.
- Excluir uma categoria remove em cascata os registros de junção; as notas continuam existindo (RN07).
- Excluir uma nota remove os vínculos dela; as categorias continuam existindo.

---

## 3. Estrutura da solução (Clean Architecture)

```
NoteKeeper.slnx
src/
├── NoteKeeper.Dominio/            # Entidades, enum Prioridade, interfaces de repositório, regras de negócio
├── NoteKeeper.Aplicacao/          # Serviços / casos de uso, DTOs, validações
├── NoteKeeper.Infraestrutura/     # EF Core: DbContext, mapeamentos, migrations, repositórios
└── NoteKeeper.WebApp/             # ASP.NET Core MVC: Controllers, ViewModels, Views, DI
tests/
├── NoteKeeper.Dominio.Testes/          # MSTest
├── NoteKeeper.Aplicacao.Testes/        # MSTest (repositórios simulados)
└── NoteKeeper.Infraestrutura.Testes/   # MSTest (integração com SQL Server real)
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

- `NoteKeeperDbContext` com `DbSet<Nota>` e `DbSet<Categoria>`.
- Configurações com `IEntityTypeConfiguration<T>`:
  - `Titulo` com `HasMaxLength` e `IsRequired` (texto vazio quando não há título).
  - Índice único **filtrado** em `Categoria.Titulo` (`[Titulo] <> ''`): permite várias categorias sem nome.
  - `Prioridade` guardada como `int`.
  - Muitos-para-muitos `Nota` ↔ `Categoria` com tabela `NotaCategoria` (com `Posicao`) e `OnDelete(Cascade)` na junção.
- A migration `AdicionaOrganizacaoDoQuadro` cria `Categorias.Posicao`, `Notas.PosicaoSemCategoria` e `NotaCategoria.Posicao`, preenche a ordem existente com `ROW_NUMBER()` e troca o índice único pelo filtrado.
- `IRepositorioNota.SelecionarPosicoesAsync` e `DefinirOrdemAsync` leem e regravam a ordem de uma coluna (considerando vínculos ainda não salvos); `IRepositorioCategoria.DefinirOrdemAsync` faz o mesmo com as colunas.
- Connection string em `appsettings.json` (LocalDB em desenvolvimento) e segredos via User Secrets, se necessário.
- Migrations aplicadas por `dotnet ef database update` (ou automaticamente em Development).

---

## 5. Validação

- **Domínio:** a entidade valida as próprias invariantes (método `Validar()` retornando a lista de erros).
- **Aplicação:** regras que dependem do banco (unicidade do título da categoria, RN04).
- **WebApp:** Data Annotations nos ViewModels para validação no cliente (jQuery Validation, que já vem no template).

---

## 6. Rotas e UI

| Tela | Rota |
|---|---|
| Lista de notas (filtro, busca, ordenação) | `/notas` |
| Notas arquivadas | `/notas/arquivadas` |
| Cadastrar / Editar nota | `/notas/cadastrar`, `/notas/editar/{id}` |
| Detalhes da nota | `/notas/detalhes/{id}` |
| Confirmar exclusão de nota | `/notas/excluir/{id}` |
| Lista de categorias | `/categorias` |
| Cadastrar / Editar categoria | `/categorias/cadastrar`, `/categorias/editar/{id}` |
| Confirmar exclusão de categoria | `/categorias/excluir/{id}` |
| Arquivar / desarquivar (POST) | `/notas/arquivar/{id}`, `/notas/desarquivar/{id}` |
| Mover nota, arrastando (POST JSON) | `/notas/mover`: `{ notaId, origemCategoriaId, destinoCategoriaId, ordemDestino }`; responde 204, 400 ou 404 com `{ mensagem }` |
| Mover nota, "Mover para…" (POST formulário) | `/notas/mover-para/{id}` (`origem`, `destino`, `urlRetorno`; `sem` = "Sem categoria") |
| Reordenar colunas (POST JSON) | `/categorias/reordenar`: lista de ids na nova ordem; responde 204 ou 400 |
| Página de erro | `/erro` (exceção não tratada) e `/erro/{codigo}` (re-execução de 404, 400, 405...) |

- Todas as ações que alteram dados são `POST` com token antiforgery (`[ValidateAntiForgeryToken]`). As rotas JSON recebem o token no header `RequestVerificationToken`, lido da meta `token-antiforgery` do layout.
- Arquivar/desarquivar, "Mover para…", cadastrar nota e cadastrar/editar categoria recebem `urlRetorno`, aceita apenas se for local (`Url.IsLocalUrl` + `LocalRedirect`), para voltar ao quadro com os filtros sem abrir brecha de *open redirect*.
- `UseStatusCodePagesWithReExecute("/erro/{0}")` mostra a página amigável mantendo o código HTTP original. Em produção, `UseExceptionHandler("/erro")` trata exceções (em Development fica a página de exceção do ASP.NET).
- Barra lateral (`BarraLateralViewComponent`) com Quadro, Arquivadas, as colunas (com contadores), "+ Nova coluna" e "Gerenciar categorias"; o item atual recebe `aria-current="page"`. Em telas largas ela recolhe para ícones (preferência salva em `localStorage`); em telas estreitas vira gaveta (offcanvas).
- Barra superior (`BarraSuperiorViewComponent`) com a busca: nas listas (`/notas` e `/notas/arquivadas`) busca na própria lista e preserva `categoria` e `ordenacao` em campos ocultos; nas demais páginas envia para `/notas`. A ordenação fica num formulário próprio acima do quadro, que preserva `busca` e `categoria`.
- Quadro em colunas (`_Quadro`, `_Coluna`, `_CartaoQuadro`), montado por `ServicoNota.SelecionarQuadroAsync` (`QuadroDto`/`ColunaDto`). As colunas ficam num contêiner flex com rolagem horizontal própria, de modo que a página não rola na horizontal; em telas estreitas cada coluna ocupa 85vw, com `scroll-snap` obrigatório. Sem JavaScript tudo funciona por formulário: "+ Adicionar nota", "+ Adicionar coluna", o nome da coluna e "Mover para…".
- `wwwroot/js/quadro.js` usa SortableJS (`forceFallback`, o mesmo arrasto no mouse e no toque, com atraso só no toque) para cartões (grupo `notas`, `sort: false` fora da ordem manual ou com busca) e colunas (pela alça). Ao soltar, envia o JSON e busca a própria página para trocar o quadro e a barra lateral, sem repetir regras no cliente. Em caso de erro, devolve o item ao lugar e mostra um aviso. Durante o arrasto o snap é desligado (`.arrastando`) para não anular a rolagem automática perto das bordas.
- A Arquivadas continua com a lista de cartões (`_Listagem`).
- `/` redireciona para `/notas`. A caixa "Criar uma nota…" envia para `POST /notas/cadastrar`; sem JavaScript ela fica sempre aberta.

Classes CSS da prioridade (bolinha colorida + rótulo, e faixa no topo do cartão do quadro): **Alta** → `prioridade-alta` (vermelho), **Média** → `prioridade-media` (laranja), **Baixa** → `prioridade-baixa` (verde). A escolha de prioridade (`_EscolhaPrioridade`) usa rádios com uma bolinha por opção.

O visual usa tokens em `wwwroot/css/site.css` (fundo `#f4f5f7`, superfície branca, texto `#16191f`, ação `#2347b5`) e raios conforme a função: 16px na caixa de criação (o único elemento com sombra), 10px nos cartões e 8px nos controles. Movimento só como resposta a uma ação (abrir a caixa, avisos), desligado com `prefers-reduced-motion`. Contraste de texto AA (mínimo 4,5:1).

---

## 7. Testes

- **Domínio:** validações (título ou descrição, tamanhos, prioridade); associação/remoção de categorias; arquivamento; `MoverEntreCategorias` (entre colunas, destino onde já está, de e para "Sem categoria", recusas).
- **Aplicação:** unicidade de categoria (só com título), categoria sem nome, exclusão de categoria desvinculando notas, filtro, busca e ordenação; `MoverAsync` (reordenar, mover, nota inexistente ou arquivada, categoria inexistente), `ReordenarAsync` e montagem das colunas na ordem manual e por prioridade.
- **Infraestrutura (integração):** cada execução cria um banco `NoteKeeperTestes_{guid}` no LocalDB aplicando as migrations reais e o apaga no final. Cobre a tradução do `FiltroNotas` para SQL, a unicidade do título sem diferenciar maiúsculas (consulta e índice único filtrado, com várias categorias sem nome), a contagem de notas por categoria, a cascata da tabela de junção, a sincronização das categorias na edição e a persistência das posições (nota nova no fim). Os testes rodam sem paralelismo e são marcados com `[TestCategory("Integracao")]`; outro servidor pode ser usado pela variável `NOTEKEEPER_TESTES_SQLSERVER`.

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

- redesign minimalista e moderno da interface (branch `feature/redesign-minimalista-moderno`, change OpenSpec `redesign-minimalista-moderno`);
- quadro estilo Trello (branch `feature/quadro-estilo-trello`, change OpenSpec `quadro-estilo-trello`).

Próximo: autenticação com ASP.NET Identity.

---

## 9. Questões resolvidas

- [x] Versão do .NET: **.NET 10 LTS**.
- [x] Tipo de identificador: **`Guid`**, gerado na aplicação.
