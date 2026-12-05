using Microsoft.EntityFrameworkCore;
using RechKeeper.Infraestrutura.Orm;

namespace RechKeeper.Infraestrutura.Testes.Compartilhado;

/// <summary>
/// Cria um banco SQL Server exclusivo para a execução dos testes (aplicando as migrations reais)
/// e o apaga no final. Por padrão usa o LocalDB; a variável de ambiente
/// <c>RECHKEEPER_TESTES_SQLSERVER</c> permite apontar para outro servidor.
/// </summary>
[TestClass]
public static class BancoDeTestes
{
    private const string VariavelConexao = "RECHKEEPER_TESTES_SQLSERVER";

    private const string ServidorPadrao =
        "Server=(localdb)\\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True";

    private static string connectionString = string.Empty;

    [AssemblyInitialize]
    public static void Inicializar(TestContext contexto)
    {
        string servidor = Environment.GetEnvironmentVariable(VariavelConexao) ?? ServidorPadrao;
        string nomeBanco = $"RechKeeperTestes_{Guid.NewGuid():N}";

        connectionString = $"{servidor};Database={nomeBanco}";

        using RechKeeperDbContext dbContext = CriarContexto();

        dbContext.Database.Migrate();
    }

    [AssemblyCleanup]
    public static void Finalizar()
    {
        using RechKeeperDbContext dbContext = CriarContexto();

        dbContext.Database.EnsureDeleted();
    }

    public static RechKeeperDbContext CriarContexto()
    {
        DbContextOptions<RechKeeperDbContext> opcoes = new DbContextOptionsBuilder<RechKeeperDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new RechKeeperDbContext(opcoes);
    }

    public static async Task LimparAsync()
    {
        await using RechKeeperDbContext dbContext = CriarContexto();

        // Os vínculos da junção NotaCategoria e os itens da lista saem em cascata.
        await dbContext.Notas.ExecuteDeleteAsync();
        await dbContext.Categorias.ExecuteDeleteAsync();
    }
}
