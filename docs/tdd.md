# NoteKeeper — TDD (Technical Design Document)

> Documento vivo. Registra as decisões técnicas e o desenho da solução.
> Requisitos de produto, regras de negócio (RNxx) e funcionalidades (RFxx) ficam em [prd.md](prd.md).
> Última atualização: 26/11/2026

---

## 1. Decisões técnicas

| Tema | Decisão |
|---|---|
| Plataforma | .NET 10 (LTS) / C# |
| Tipo de aplicação | ASP.NET Core MVC (Razor Views) |
| Persistência | SQL Server + Entity Framework Core (Code First, migrations) |
| Arquitetura | Clean Architecture |
| UI | Bootstrap 5 + Bootstrap Icons |
| Testes | MSTest (unitários de domínio e aplicação) |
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
├── NoteKeeper.Dominio.Testes/     # MSTest
└── NoteKeeper.Aplicacao.Testes/   # MSTest (repositórios simulados)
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

Classes Bootstrap da prioridade: **Alta** → `bg-danger`, **Média** → `bg-warning`, **Baixa** → `bg-secondary`.

---

## 7. Testes

- **Domínio:** validações de título, descrição e prioridade; associação/remoção de categorias; arquivamento.
- **Aplicação:** unicidade de categoria, exclusão de categoria desvinculando notas, filtro, busca e ordenação.

---

## 8. Roadmap técnico

| Fase | Entregas técnicas |
|---|---|
| **0. Setup** | `NoteKeeper.slnx` e projetos, referências entre camadas, EF Core + SQL Server, layout Bootstrap |
| **1. Categorias** | Entidade, mapeamento, migration, CRUD, testes |
| **2. Notas** | Entidade, enum, relação N:N, CRUD com seleção de categorias, testes |
| **3. Organização** | Consultas de filtro, busca e ordenação |
| **4. Arquivamento** | Ações de arquivar/desarquivar, rota de arquivadas |
| **5. Polimento** | Mensagens de feedback, páginas de erro, revisão de testes |

Pós-MVP: autenticação com ASP.NET Identity.

---

## 9. Questões resolvidas

- [x] Versão do .NET: **.NET 10 LTS**.
- [x] Tipo de identificador: **`Guid`**, gerado na aplicação.
