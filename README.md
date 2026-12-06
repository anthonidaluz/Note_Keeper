# RechKeeper
<img width="1920" height="891" alt="chrome_hpXFFh0u6X" src="https://github.com/user-attachments/assets/9673149a-c5d3-4503-88e8-48f1f16736ac" />

Aplicação web para criar e organizar anotações por **prioridade**, no estilo do Google Keep, feita em ASP.NET Core MVC com Clean Architecture.

- Notas com título e/ou descrição e prioridade (Baixa, Média, Alta).
- Categorias com nome e cor, numa tela própria que mostra as notas recentes de cada uma; a nota pode ter várias, e uma linha acima do mural filtra por categoria.
- Listas de tarefas com caixas de seleção, marcáveis direto no cartão.
- Cor do cartão, escolhida pelo ícone de paleta.
- Ordenação por prioridade, por data ou personalizada: notas e categorias se reorganizam arrastando os cartões.
- Notas fixadas no topo do mural, pelo alfinete do cartão.
- Arquivamento, com uma visão "Arquivadas" que tem a mesma ordenação.
- Arquivar e excluir com "Desfazer", sem páginas de confirmação.
- Interface em tema escuro, com a caixa "Criar uma nota…" e um mural de cartões; a edição abre num modal no próprio mural, e salvar atualiza o mural sem recarregar a página.

Os requisitos estão em [docs/prd.md](docs/prd.md) e as decisões técnicas em [docs/tdd.md](docs/tdd.md).

## Tecnologias

- .NET 10 / C# e ASP.NET Core MVC (Razor Views)
- Entity Framework Core 10 + SQL Server (LocalDB em desenvolvimento)
- Bootstrap 5 e Bootstrap Icons (servidos localmente)
- MSTest

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) (versão fixada em `global.json`)
- SQL Server LocalDB (`(localdb)\MSSQLLocalDB`), que vem com o Visual Studio ou pode ser instalado à parte
- Opcional: `dotnet tool install --global dotnet-ef`, para gerenciar migrations

## Como executar

```bash
dotnet run --project src/RechKeeper.WebApp --launch-profile http
```

Acesse **http://localhost:5218**. Em Development as migrations são aplicadas automaticamente na inicialização e o banco `NoteKeeperDb` é criado no LocalDB (o banco manteve o nome anterior ao RechKeeper para preservar as notas já cadastradas).

A connection string fica em `src/RechKeeper.WebApp/appsettings.json` (chave `ConnectionStrings:SqlServer`). Para usar outro servidor, altere essa chave ou use User Secrets.

## Testes

```bash
dotnet test
```

| Projeto | Tipo | Observação |
|---|---|---|
| `RechKeeper.Dominio.Testes` | Unitário | Entidades (nota e categoria), validações e `FiltroNotas` em memória |
| `RechKeeper.Aplicacao.Testes` | Unitário | Serviços com repositórios simulados |
| `RechKeeper.Infraestrutura.Testes` | Integração | Repositórios contra SQL Server real |

Os testes de integração criam um banco temporário `RechKeeperTestes_{guid}` no LocalDB e o apagam no final. Para rodar só os unitários:

```bash
dotnet test --filter "TestCategory!=Integracao"
```

Para usar outro servidor nos testes de integração, defina `RECHKEEPER_TESTES_SQLSERVER` com uma connection string **sem** o nome do banco, por exemplo `Server=localhost;User Id=sa;Password=...;TrustServerCertificate=True`.

## Estrutura

```
src/
├── RechKeeper.Dominio/          # Entidades (Nota, Categoria), enums, FiltroNotas, interfaces de repositório
├── RechKeeper.Aplicacao/        # Serviços (casos de uso), DTOs, Resultado
├── RechKeeper.Infraestrutura/   # EF Core: DbContext, mapeamentos, migrations, repositórios
└── RechKeeper.WebApp/           # Controllers, ViewModels, Views, DI
tests/
├── RechKeeper.Dominio.Testes/
├── RechKeeper.Aplicacao.Testes/
└── RechKeeper.Infraestrutura.Testes/
```

## Migrations

```bash
dotnet ef migrations add NomeDaMigration --project src/RechKeeper.Infraestrutura --startup-project src/RechKeeper.WebApp --output-dir Orm/Migrations
dotnet ef database update --project src/RechKeeper.Infraestrutura --startup-project src/RechKeeper.WebApp
```

## Fluxo de trabalho

Cada fase do roadmap é desenvolvida numa branch `feature/fase-N-<nome>` criada a partir do `main` e integrada com merge `--no-ff`.
