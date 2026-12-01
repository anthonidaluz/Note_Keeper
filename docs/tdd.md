# NoteKeeper — TDD (Technical Design Document)

> Documento vivo. Registra as decisões técnicas e o desenho da solução.
> Requisitos de produto, regras de negócio (RNxx) e funcionalidades (RFxx) ficam em [prd.md](prd.md).
> Última atualização: 01/12/2026: redesign minimalista e moderno da interface (MVP concluído nas fases 0 a 5).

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
| Exclusão | Física (nota); desvinculação em cascata (categoria) |

---

## 2. Modelo de domínio

### 2.1 Entidades

#### Nota

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | Obrigatório, 2 a 100 caracteres (RN01, RN02) |
| `Descricao` | `string?` | Opcional, até 1000 caracteres (RN02) |
| `Prioridade` | `Prioridade` (enum) | Obrigatório: `Baixa`, `Media`, `Alta` |
| `Arquivada` | `bool` | Padrão `false` (RN08) |
| `DataCriacao` | `DateTime` | Definida na criação, imutável (RN09) |
| `DataAtualizacao` | `DateTime?` | Atualizada a cada edição (RN09) |
| `Categorias` | `List<Categoria>` | 0..N, sem repetição (RN05) |

#### Categoria

| Campo | Tipo | Regras |
|---|---|---|
| `Id` | `Guid` | Gerado na criação |
| `Titulo` | `string` | Obrigatório, 2 a 50 caracteres, **único** sem diferenciar maiúsculas/minúsculas (RN01, RN03, RN04) |
| `Notas` | `List<Nota>` | 0..N |

#### Enum `Prioridade`

```csharp
public enum Prioridade { Baixa = 0, Media = 1, Alta = 2 }
```

O valor numérico permite ordenar diretamente (Alta → Baixa).

#### Enum `OrdenacaoNotas` e `FiltroNotas`

```csharp
public enum OrdenacaoNotas { Prioridade = 0, MaisRecentes = 1, MaisAntigas = 2 }
```

`FiltroNotas` (record no domínio) reúne os critérios da listagem: `Arquivadas`, `CategoriaId`, `SemCategoria`, `Busca` e `Ordenacao`. O método `Aplicar(IQueryable<Nota>)` monta a consulta uma única vez:

- no repositório EF Core, é traduzido para SQL (`EXISTS` para categoria, `LIKE` parametrizado para a busca, `ORDER BY`);
- nos testes, roda em memória sobre os repositórios simulados.

Assim as regras de filtro (RF10–RF13) ficam num só lugar e são testadas nos dois cenários.

### 2.2 Relacionamento

```
Nota  N ─────── N  Categoria
        (NotaCategoria)
```

- Tabela de junção `NotaCategoria (NotaId, CategoriaId)`, configurada pelo EF Core (skip navigation).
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
  - `Titulo` com `HasMaxLength` e `IsRequired`.
  - Índice único em `Categoria.Titulo`.
  - `Prioridade` guardada como `int`.
  - Muitos-para-muitos `Nota` ↔ `Categoria` com tabela `NotaCategoria` e `OnDelete(Cascade)` na junção.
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
| Página de erro | `/erro` (exceção não tratada) e `/erro/{codigo}` (re-execução de 404, 400, 405...) |

- Todas as ações que alteram dados são `POST` com token antiforgery (`[ValidateAntiForgeryToken]`).
- Arquivar/desarquivar recebem `urlRetorno`, aceita apenas se for local (`Url.IsLocalUrl` + `LocalRedirect`), para voltar à listagem com os filtros sem abrir brecha de *open redirect*.
- `UseStatusCodePagesWithReExecute("/erro/{0}")` mostra a página amigável mantendo o código HTTP original. Em produção, `UseExceptionHandler("/erro")` trata exceções (em Development fica a página de exceção do ASP.NET).
- Barra lateral (`BarraLateralViewComponent`) com Notas, Arquivadas e atalhos de filtro por categoria; o item atual recebe `aria-current="page"`. Em telas largas ela recolhe (preferência salva em `localStorage`); em telas estreitas vira gaveta (offcanvas).
- Barra superior (`BarraSuperiorViewComponent`) com a busca: nas listas (`/notas` e `/notas/arquivadas`) busca na própria lista e preserva `categoria` e `ordenacao` em campos ocultos; nas demais páginas envia para `/notas`. A ordenação fica num formulário próprio acima do quadro, que preserva `busca` e `categoria`.
- Quadro de cartões em alvenaria: sem JavaScript é um CSS Grid simples; com JavaScript (`site.js`) usa linhas de 1px e cada cartão recebe `grid-row-end: span N` pela própria altura (recalculado com `ResizeObserver`). A ordem do HTML continua sendo a da ordenação, lida por linha.
- `/` redireciona para `/notas`. A caixa "Criar uma nota…" envia para `POST /notas/cadastrar`; sem JavaScript ela fica sempre aberta.

Classes CSS da prioridade (ponto colorido + rótulo): **Alta** → `prioridade-alta`, **Média** → `prioridade-media`, **Baixa** → `prioridade-baixa`.

O visual usa tokens em `wwwroot/css/site.css` (fundo `#f4f5f7`, superfície branca, texto `#16191f`, ação `#2347b5`) e raios conforme a função: 16px na caixa de criação (o único elemento com sombra), 10px nos cartões e 8px nos controles. Movimento só como resposta a uma ação (abrir a caixa, avisos), desligado com `prefers-reduced-motion`. Contraste de texto AA (mínimo 4,5:1).

---

## 7. Testes

- **Domínio:** validações de título, descrição e prioridade; associação/remoção de categorias; arquivamento.
- **Aplicação:** unicidade de categoria, exclusão de categoria desvinculando notas, filtro, busca e ordenação.
- **Infraestrutura (integração):** cada execução cria um banco `NoteKeeperTestes_{guid}` no LocalDB aplicando as migrations reais e o apaga no final. Cobre a tradução do `FiltroNotas` para SQL, a unicidade do título sem diferenciar maiúsculas (consulta e índice único), a contagem de notas por categoria, a cascata da tabela de junção e a sincronização das categorias na edição. Os testes rodam sem paralelismo e são marcados com `[TestCategory("Integracao")]`; outro servidor pode ser usado pela variável `NOTEKEEPER_TESTES_SQLSERVER`.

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

Pós-MVP: redesign minimalista e moderno da interface (branch `feature/redesign-minimalista-moderno`, change OpenSpec `redesign-minimalista-moderno`). Próximo: autenticação com ASP.NET Identity.

---

## 9. Questões resolvidas

- [x] Versão do .NET: **.NET 10 LTS**.
- [x] Tipo de identificador: **`Guid`**, gerado na aplicação.
