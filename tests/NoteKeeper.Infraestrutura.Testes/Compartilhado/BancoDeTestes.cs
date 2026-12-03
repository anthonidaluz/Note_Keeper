using Microsoft.EntityFrameworkCore;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.Testes.Compartilhado;

/// <summary>
/// Cria um banco SQL Server exclusivo para a execução dos testes (aplicando as migrations reais)
/// e o apaga no final. Por padrão usa o LocalDB; a variável de ambiente
/// <c>NOTEKEEPER_TESTES_SQLSERVER</c> permite apontar para outro servidor.
/// </summary>
[TestClass]
public static class BancoDeTestes
{
    private const string VariavelConexao = "NOTEKEEPER_TESTES_SQLSERVER";

    private const string ServidorPadrao =
        "Server=(localdb)\\MSSQLLocalDB;Trusted_Connection=True;TrustServerCertificate=True";

    private static string connectionString = string.Empty;

    [AssemblyInitialize]
    public static void Inicializar(TestContext contexto)
    {
        string servidor = Environment.GetEnvironmentVariable(VariavelConexao) ?? ServidorPadrao;
        string nomeBanco = $"NoteKeeperTestes_{Guid.NewGuid():N}";

        connectionString = $"{servidor};Database={nomeBanco}";

        using NoteKeeperDbContext dbContext = CriarContexto();

        dbContext.Database.Migrate();
    }

    [AssemblyCleanup]
    public static void Finalizar()
    {
        using NoteKeeperDbContext dbContext = CriarContexto();

        dbContext.Database.EnsureDeleted();
    }

    public static NoteKeeperDbContext CriarContexto()
    {
        DbContextOptions<NoteKeeperDbContext> opcoes = new DbContextOptionsBuilder<NoteKeeperDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new NoteKeeperDbContext(opcoes);
    }

    public static async Task LimparAsync()
    {
        await using NoteKeeperDbContext dbContext = CriarContexto();

        // Os vínculos da junção NotaCategoria e os itens da lista saem em cascata.
        await dbContext.Notas.ExecuteDeleteAsync();
        await dbContext.Categorias.ExecuteDeleteAsync();
    }
}
