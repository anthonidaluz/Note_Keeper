using Microsoft.EntityFrameworkCore;
using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Dominio.ModuloNota;
using RechKeeper.Infraestrutura.ModuloNota;
using RechKeeper.Infraestrutura.Orm;
using RechKeeper.Infraestrutura.Testes.Compartilhado;

namespace RechKeeper.Infraestrutura.Testes.ModuloNota;

[TestClass]
[TestCategory("Integracao")]
public sealed class RepositorioNotaEmOrmTestes
{
    private Nota relatorio = null!;
    private Nota mercado = null!;
    private Nota ideia = null!;
    private Nota viagem = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        await BancoDeTestes.LimparAsync();

        // Criadas em sequência para garantir datas de criação crescentes.
        relatorio = CriarNota("Relatório mensal", "Enviar para a diretoria", Prioridade.Alta);
        mercado = CriarNota("Mercado", "Comprar café e leite", Prioridade.Baixa);
        ideia = CriarNota("Ideia de projeto", null, Prioridade.Media);
        viagem = CriarNota("Viagem", "Reservar hotel para o RELATÓRIO anual", Prioridade.Alta);

        await using RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        dbContext.Notas.AddRange(relatorio, mercado, ideia, viagem);

        await dbContext.SaveChangesAsync();
    }

    [TestMethod]
    public async Task Filtro_padrao_deve_ordenar_por_prioridade_e_mais_recente_no_banco()
    {
        List<Nota> resultado = await SelecionarAsync(new FiltroNotas());

        CollectionAssert.AreEqual(Ids(viagem, relatorio, ideia, mercado), Ids(resultado));
    }

    [TestMethod]
    [DataRow("relatório")]
    [DataRow("RELATÓRIO")]
    [DataRow("  Relatório  ")]
    public async Task Busca_deve_ser_traduzida_para_sql_sem_diferenciar_maiusculas(string busca)
    {
        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { Busca = busca });

        CollectionAssert.AreEquivalent(Ids(relatorio, viagem), Ids(resultado));
    }

    [TestMethod]
    public async Task Busca_deve_considerar_a_descricao()
    {
        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { Busca = "café" });

        CollectionAssert.AreEqual(Ids(mercado), Ids(resultado));
    }

    [TestMethod]
    public async Task Deve_separar_ativas_de_arquivadas_combinando_filtros()
    {
        await AlterarAsync(relatorio.Id, n => n.Arquivar());
        await AlterarAsync(viagem.Id, n => n.Arquivar());

        List<Nota> ativas = await SelecionarAsync(new FiltroNotas());
        List<Nota> arquivadas = await SelecionarAsync(new FiltroNotas
        {
            Arquivadas = true,
            Busca = "relatório",
            Ordenacao = OrdenacaoNotas.MaisAntigas
        });

        CollectionAssert.AreEqual(Ids(ideia, mercado), Ids(ativas));
        CollectionAssert.AreEqual(Ids(relatorio, viagem), Ids(arquivadas));
    }

    [TestMethod]
    public async Task Editar_deve_persistir_os_dados()
    {
        await AlterarAsync(viagem.Id, n => n.Atualizar("Viagem de férias", n.Descricao, Prioridade.Baixa));

        await using RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(dbContext).SelecionarPorIdAsync(viagem.Id);

        Assert.IsNotNull(salva);
        Assert.AreEqual("Viagem de férias", salva.Titulo);
        Assert.AreEqual(Prioridade.Baixa, salva.Prioridade);
        Assert.IsNotNull(salva.DataAtualizacao);
    }

    [TestMethod]
    public async Task Excluir_deve_remover_a_nota()
    {
        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            Nota? nota = await repositorio.SelecionarPorIdAsync(viagem.Id);

            repositorio.Excluir(nota!);
            await dbContext.CommitAsync();
        }

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.IsFalse(await verificacao.Notas.AnyAsync(n => n.Id == viagem.Id));
        Assert.AreEqual(3, await verificacao.Notas.CountAsync());
    }

    [TestMethod]
    public async Task Nota_so_com_descricao_deve_ser_salva()
    {
        Nota semTitulo = new(null, "Só a descrição", Prioridade.Media);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(semTitulo);
            await dbContext.CommitAsync();
        }

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(string.Empty, (await verificacao.Notas.SingleAsync(n => n.Id == semTitulo.Id)).Titulo);
    }

    private static async Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        await using RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        return await new RepositorioNotaEmOrm(dbContext).SelecionarAsync(filtro);
    }

    private static async Task AlterarAsync(Guid id, Action<Nota> alteracao)
    {
        await using RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        RepositorioNotaEmOrm repositorio = new(dbContext);

        Nota? nota = await repositorio.SelecionarPorIdAsync(id);
        alteracao(nota!);
        repositorio.Editar(nota!);

        await dbContext.CommitAsync();
    }

    [TestMethod]
    public async Task Cor_e_lista_devem_ser_salvas_e_carregadas()
    {
        Nota lista = new(null, null, Prioridade.Media, Cor.Verde, [new(null, "Pão"), new(null, "Leite", true)]);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(lista);
            await dbContext.CommitAsync();
        }

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(lista.Id);

        Assert.IsNotNull(salva);
        Assert.AreEqual(Cor.Verde, salva.Cor);
        List<ItemChecklist> itens = salva.Itens.OrderBy(i => i.Ordem).ToList();
        CollectionAssert.AreEqual(new[] { "Pão", "Leite" }, itens.Select(i => i.Texto).ToArray());
        Assert.IsTrue(itens[1].Concluido);
    }

    [TestMethod]
    public async Task Editar_deve_incluir_atualizar_e_remover_itens()
    {
        Nota lista = new("Mercado", null, Prioridade.Media, itens: [new(null, "Pão"), new(null, "Leite")]);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(lista);
            await dbContext.CommitAsync();
        }

        Guid pao = lista.Itens.Single(i => i.Texto == "Pão").Id;

        await AlterarAsync(lista.Id, n => n.Atualizar("Mercado", null, Prioridade.Media, Cor.Padrao,
            [new(pao, "Pão integral", true), new(null, "Café")]));

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(lista.Id);

        List<ItemChecklist> itens = salva!.Itens.OrderBy(i => i.Ordem).ToList();
        CollectionAssert.AreEqual(new[] { "Pão integral", "Café" }, itens.Select(i => i.Texto).ToArray());
        Assert.AreEqual(pao, itens[0].Id);
        Assert.IsTrue(itens[0].Concluido);
    }

    [TestMethod]
    public async Task AlternarItem_e_DefinirCor_devem_ser_persistidos()
    {
        Nota lista = new(null, null, Prioridade.Media, itens: [new(null, "Pão")]);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(lista);
            await dbContext.CommitAsync();
        }

        Guid item = lista.Itens.Single().Id;

        await AlterarAsync(lista.Id, n =>
        {
            n.AlternarItem(item);
            n.DefinirCor(Cor.Roxo);
        });

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(lista.Id);

        Assert.AreEqual(Cor.Roxo, salva!.Cor);
        Assert.IsTrue(salva.Itens.Single().Concluido);
    }

    [TestMethod]
    public async Task Busca_deve_considerar_os_itens_da_lista()
    {
        Nota lista = new("Compras", null, Prioridade.Baixa, itens: [new(null, "Pilhas AA")]);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(lista);
            await dbContext.CommitAsync();
        }

        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { Busca = "pilhas" });

        CollectionAssert.AreEqual(Ids(lista), Ids(resultado));
    }

    [TestMethod]
    public async Task Excluir_deve_remover_os_itens_junto()
    {
        Nota lista = new(null, null, Prioridade.Baixa, itens: [new(null, "Pão")]);

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(lista);
            await dbContext.CommitAsync();
        }

        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            repositorio.Excluir((await repositorio.SelecionarPorIdAsync(lista.Id))!);
            await dbContext.CommitAsync();
        }

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(0, await verificacao.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM ItensChecklist").SingleAsync());
    }

    [TestMethod]
    public async Task Ordem_personalizada_deve_ser_persistida_e_traduzida_para_sql()
    {
        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            Dictionary<Guid, int> posicoes = new() { [mercado.Id] = 1, [relatorio.Id] = 2, [ideia.Id] = 3 };

            foreach (Nota nota in await repositorio.SelecionarTodosAsync())
            {
                nota.DefinirPosicao(posicoes.GetValueOrDefault(nota.Id));
                repositorio.Editar(nota);
            }

            await dbContext.CommitAsync();
        }

        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { Ordenacao = OrdenacaoNotas.Personalizada });

        CollectionAssert.AreEqual(Ids(viagem, mercado, relatorio, ideia), Ids(resultado));
    }

    [TestMethod]
    public async Task Fixacao_deve_ser_persistida()
    {
        await using (RechKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            Nota nota = (await repositorio.SelecionarPorIdAsync(ideia.Id))!;
            nota.DefinirFixacao(true);
            repositorio.Editar(nota);
            await dbContext.CommitAsync();
        }

        await using RechKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.IsTrue((await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(ideia.Id))!.Fixada);
        Assert.IsFalse((await new RepositorioNotaEmOrm(verificacao).SelecionarPorIdAsync(mercado.Id))!.Fixada);
    }

    private static Guid[] Ids(params IEnumerable<EntidadeBase> entidades)
    {
        return entidades.Select(e => e.Id).ToArray();
    }

    private static Nota CriarNota(string titulo, string? descricao, Prioridade prioridade)
    {
        Thread.Sleep(5);

        return new Nota(titulo, descricao, prioridade);
    }
}
