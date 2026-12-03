using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.ModuloCategoria;
using NoteKeeper.Infraestrutura.ModuloNota;
using NoteKeeper.Infraestrutura.Orm;
using NoteKeeper.Infraestrutura.Testes.Compartilhado;

namespace NoteKeeper.Infraestrutura.Testes.ModuloCategoria;

[TestClass]
[TestCategory("Integracao")]
public sealed class RepositorioCategoriaEmOrmTestes
{
    private Categoria trabalho = null!;
    private Categoria casa = null!;
    private Nota relatorio = null!;
    private Nota planilha = null!;
    private Nota antiga = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        await BancoDeTestes.LimparAsync();

        trabalho = new Categoria("Trabalho", Cor.Azul);
        casa = new Categoria("Casa");

        relatorio = new Nota("Relatório", null, Prioridade.Alta, categorias: [trabalho]);
        planilha = new Nota("Planilha", null, Prioridade.Media, categorias: [trabalho, casa]);
        antiga = new Nota("Antiga", null, Prioridade.Baixa, categorias: [trabalho]);
        antiga.Arquivar();

        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        dbContext.Categorias.AddRange(trabalho, casa);
        dbContext.Notas.AddRange(relatorio, planilha, antiga);

        await dbContext.SaveChangesAsync();
    }

    [TestMethod]
    [DataRow("Trabalho")]
    [DataRow("TRABALHO")]
    [DataRow(" trabalho ")]
    public async Task ExisteComTitulo_nao_deve_diferenciar_maiusculas(string titulo)
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        RepositorioCategoriaEmOrm repositorio = new(dbContext);

        Assert.IsTrue(await repositorio.ExisteComTituloAsync(titulo));
        Assert.IsFalse(await repositorio.ExisteComTituloAsync(titulo, trabalho.Id));
    }

    [TestMethod]
    public async Task Contagem_deve_considerar_so_as_notas_ativas()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        Dictionary<Guid, int> quantidades = await new RepositorioCategoriaEmOrm(dbContext).ContarNotasAtivasPorCategoriaAsync();

        Assert.AreEqual(2, quantidades[trabalho.Id]);
        Assert.AreEqual(1, quantidades[casa.Id]);
    }

    [TestMethod]
    public async Task Notas_recentes_devem_trazer_so_as_ativas_e_respeitar_a_quantidade()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        RepositorioCategoriaEmOrm repositorio = new(dbContext);

        Dictionary<Guid, List<ResumoNota>> recentes = await repositorio.SelecionarNotasRecentesPorCategoriaAsync(3);
        Dictionary<Guid, List<ResumoNota>> limitadas = await repositorio.SelecionarNotasRecentesPorCategoriaAsync(1);

        CollectionAssert.AreEquivalent(new[] { relatorio.Id, planilha.Id }, recentes[trabalho.Id].Select(n => n.Id).ToArray());
        Assert.AreEqual("Planilha", recentes[casa.Id].Single().Titulo);
        Assert.HasCount(1, limitadas[trabalho.Id]);
    }

    [TestMethod]
    public async Task SelecionarPorIds_deve_ignorar_ids_inexistentes()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        List<Categoria> categorias = await new RepositorioCategoriaEmOrm(dbContext)
            .SelecionarPorIdsAsync([casa.Id, Guid.NewGuid()]);

        Assert.AreEqual(casa.Id, categorias.Single().Id);
    }

    [TestMethod]
    public async Task Excluir_categoria_deve_manter_as_notas_e_remover_so_o_vinculo()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioCategoriaEmOrm repositorio = new(dbContext);
            repositorio.Excluir((await repositorio.SelecionarPorIdAsync(trabalho.Id))!);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(planilha.Id);

        Assert.HasCount(3, await verificacao.Notas.ToListAsync());
        Assert.AreEqual(casa.Id, salva!.Categorias.Single().Id);
    }

    [TestMethod]
    public async Task Nota_deve_ser_carregada_com_as_categorias_e_o_filtro_deve_virar_sql()
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        RepositorioNotaEmOrm repositorio = new(dbContext);

        List<Nota> doTrabalho = await repositorio.SelecionarAsync(new FiltroNotas { CategoriaId = trabalho.Id });

        CollectionAssert.AreEquivalent(new[] { relatorio.Id, planilha.Id }, doTrabalho.Select(n => n.Id).ToArray());
        Assert.HasCount(2, doTrabalho.Single(n => n.Id == planilha.Id).Categorias);
    }

    [TestMethod]
    public async Task Editar_nota_deve_trocar_os_vinculos()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorioNota = new(dbContext);
            Nota nota = (await repositorioNota.SelecionarPorIdAsync(relatorio.Id))!;
            List<Categoria> novas = await new RepositorioCategoriaEmOrm(dbContext).SelecionarPorIdsAsync([casa.Id]);

            nota.Atualizar(nota.Titulo, null, nota.Prioridade, categorias: novas);
            repositorioNota.Editar(nota);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(relatorio.Id);

        Assert.AreEqual(casa.Id, salva!.Categorias.Single().Id);
    }
}
