using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.ModuloCategoria;
using NoteKeeper.Infraestrutura.Orm;
using NoteKeeper.Infraestrutura.Testes.Compartilhado;

namespace NoteKeeper.Infraestrutura.Testes.ModuloCategoria;

[TestClass]
[TestCategory("Integracao")]
public sealed class RepositorioCategoriaEmOrmTestes
{
    private Categoria trabalho = null!;
    private Categoria pessoal = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        await BancoDeTestes.LimparAsync();

        trabalho = new Categoria("Trabalho");
        pessoal = new Categoria("Pessoal");

        Nota ativa = new("Reunião", null, Prioridade.Alta, [trabalho]);
        Nota arquivada = new("Relatório", null, Prioridade.Baixa, [trabalho, pessoal]);
        arquivada.Arquivar();

        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        dbContext.Categorias.AddRange(trabalho, pessoal, new Categoria("Vazia"));
        dbContext.Notas.AddRange(ativa, arquivada);

        await dbContext.SaveChangesAsync();
    }

    [TestMethod]
    [DataRow("trabalho")]
    [DataRow("TRABALHO")]
    [DataRow("  Trabalho ")]
    public async Task ExisteComTitulo_nao_deve_diferenciar_maiusculas(string titulo)
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        Assert.IsTrue(await new RepositorioCategoriaEmOrm(dbContext).ExisteComTituloAsync(titulo));
    }

    [TestMethod]
    public async Task ExisteComTitulo_deve_ignorar_a_propria_categoria()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        Assert.IsFalse(await new RepositorioCategoriaEmOrm(dbContext).ExisteComTituloAsync("trabalho", trabalho.Id));
    }

    [TestMethod]
    public async Task Indice_unico_deve_permitir_varias_categorias_sem_titulo()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Categorias.AddRange(new Categoria(""), new Categoria(null));
            await dbContext.SaveChangesAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(2, await verificacao.Categorias.CountAsync(c => c.Titulo == ""));
    }

    [TestMethod]
    public async Task Posicao_da_categoria_deve_ser_persistida()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            Categoria categoria = await dbContext.Categorias.SingleAsync(c => c.Id == pessoal.Id);
            categoria.DefinirPosicao(7);
            await dbContext.SaveChangesAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(7L, (await verificacao.Categorias.SingleAsync(c => c.Id == pessoal.Id)).Posicao);
    }

    [TestMethod]
    public async Task Indice_unico_deve_impedir_titulo_repetido_com_outra_caixa()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        dbContext.Categorias.Add(new Categoria("TRABALHO"));

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    [TestMethod]
    public async Task ContarNotas_deve_incluir_arquivadas_e_categorias_sem_notas()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        Dictionary<Guid, int> quantidades = await new RepositorioCategoriaEmOrm(dbContext).ContarNotasPorCategoriaAsync();

        Assert.HasCount(3, quantidades);
        Assert.AreEqual(2, quantidades[trabalho.Id]);
        Assert.AreEqual(1, quantidades[pessoal.Id]);
        Assert.AreEqual(1, quantidades.Values.Count(q => q == 0));
    }

    [TestMethod]
    public async Task Excluir_categoria_deve_desvincular_as_notas_sem_apaga_las()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioCategoriaEmOrm repositorio = new(dbContext);
            Categoria? categoria = await repositorio.SelecionarPorIdAsync(trabalho.Id);

            repositorio.Excluir(categoria!);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        List<Nota> notas = await verificacao.Notas.Include(n => n.Categorias).ToListAsync();

        Assert.HasCount(2, notas);
        Assert.IsEmpty(notas.Single(n => n.Titulo == "Reunião").Categorias);
        CollectionAssert.AreEqual(
            new[] { pessoal.Id },
            notas.Single(n => n.Titulo == "Relatório").Categorias.Select(c => c.Id).ToArray());
    }
}
