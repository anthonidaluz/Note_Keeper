using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.ModuloNota;
using NoteKeeper.Infraestrutura.Orm;
using NoteKeeper.Infraestrutura.Testes.Compartilhado;

namespace NoteKeeper.Infraestrutura.Testes.ModuloNota;

[TestClass]
[TestCategory("Integracao")]
public sealed class RepositorioNotaEmOrmTestes
{
    private Categoria trabalho = null!;
    private Categoria pessoal = null!;

    private Nota relatorio = null!;
    private Nota mercado = null!;
    private Nota ideia = null!;
    private Nota viagem = null!;

    [TestInitialize]
    public async Task Inicializar()
    {
        await BancoDeTestes.LimparAsync();

        trabalho = new Categoria("Trabalho");
        pessoal = new Categoria("Pessoal");

        // Criadas em sequência para garantir datas de criação crescentes.
        relatorio = CriarNota("Relatório mensal", "Enviar para a diretoria", Prioridade.Alta, trabalho);
        mercado = CriarNota("Mercado", "Comprar café e leite", Prioridade.Baixa, pessoal);
        ideia = CriarNota("Ideia de projeto", null, Prioridade.Media);
        viagem = CriarNota("Viagem", "Reservar hotel para o RELATÓRIO anual", Prioridade.Alta, trabalho, pessoal);

        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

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
    public async Task Deve_filtrar_por_categoria_e_trazer_as_categorias_carregadas()
    {
        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { CategoriaId = pessoal.Id });

        CollectionAssert.AreEquivalent(Ids(mercado, viagem), Ids(resultado));

        Nota notaViagem = resultado.Single(n => n.Id == viagem.Id);
        CollectionAssert.AreEquivalent(Ids(trabalho, pessoal), Ids(notaViagem.Categorias));
    }

    [TestMethod]
    public async Task Deve_filtrar_notas_sem_categoria()
    {
        List<Nota> resultado = await SelecionarAsync(new FiltroNotas { SemCategoria = true });

        CollectionAssert.AreEqual(Ids(ideia), Ids(resultado));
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
            CategoriaId = trabalho.Id,
            Busca = "relatório",
            Ordenacao = OrdenacaoNotas.MaisAntigas
        });

        CollectionAssert.AreEqual(Ids(ideia, mercado), Ids(ativas));
        CollectionAssert.AreEqual(Ids(relatorio, viagem), Ids(arquivadas));
    }

    [TestMethod]
    public async Task Editar_deve_persistir_a_sincronizacao_de_categorias()
    {
        await AlterarAsync(viagem.Id, n => n.Atualizar(n.Titulo, n.Descricao, n.Prioridade, [pessoal]));

        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        Nota? salva = await new RepositorioNotaEmOrm(dbContext).SelecionarPorIdAsync(viagem.Id);

        Assert.IsNotNull(salva);
        CollectionAssert.AreEqual(Ids(pessoal), Ids(salva.Categorias));
        Assert.IsNotNull(salva.DataAtualizacao);
    }

    [TestMethod]
    public async Task Excluir_nota_deve_manter_as_categorias()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            Nota? nota = await repositorio.SelecionarPorIdAsync(viagem.Id);

            repositorio.Excluir(nota!);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.IsFalse(await verificacao.Notas.AnyAsync(n => n.Id == viagem.Id));
        Assert.AreEqual(2, await verificacao.Categorias.CountAsync());
    }

    [TestMethod]
    public async Task Mover_e_reordenar_deve_persistir_a_troca_de_coluna_e_as_posicoes()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            RepositorioNotaEmOrm repositorio = new(dbContext);
            Nota nota = (await repositorio.SelecionarPorIdAsync(relatorio.Id))!;
            Categoria destino = await dbContext.Categorias.SingleAsync(c => c.Id == pessoal.Id);
            Categoria origem = nota.Categorias.Single(c => c.Id == trabalho.Id);

            Assert.IsEmpty(nota.MoverEntreCategorias(origem, destino));

            // A nota movida ainda não foi salva na coluna de destino: o repositório precisa enxergar o vínculo novo.
            await repositorio.DefinirOrdemAsync(pessoal.Id, [relatorio.Id, viagem.Id, mercado.Id]);

            await dbContext.CommitAsync();
        }

        Dictionary<Guid, long> posicoes = await PosicoesDaColunaAsync(pessoal.Id);

        CollectionAssert.AreEqual(Ids(relatorio, viagem, mercado), posicoes.OrderBy(p => p.Value).Select(p => p.Key).ToArray());
        Assert.AreEqual(0L, posicoes[relatorio.Id]);
        Assert.IsFalse((await PosicoesDaColunaAsync(trabalho.Id)).ContainsKey(relatorio.Id));
    }

    [TestMethod]
    public async Task Nota_nova_deve_entrar_no_fim_de_uma_coluna_reordenada()
    {
        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            await new RepositorioNotaEmOrm(dbContext).DefinirOrdemAsync(trabalho.Id, [viagem.Id, relatorio.Id]);
            await dbContext.CommitAsync();
        }

        Nota nova;

        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            Categoria categoria = await dbContext.Categorias.SingleAsync(c => c.Id == trabalho.Id);
            nova = new Nota("Nova", null, Prioridade.Baixa, [categoria]);
            dbContext.Notas.Add(nova);
            await dbContext.CommitAsync();
        }

        Dictionary<Guid, long> posicoes = await PosicoesDaColunaAsync(trabalho.Id);

        CollectionAssert.AreEqual(Ids(viagem, relatorio, nova), posicoes.OrderBy(p => p.Value).Select(p => p.Key).ToArray());
    }

    [TestMethod]
    public async Task Ordem_de_sem_categoria_deve_ficar_na_propria_nota()
    {
        Nota outra = CriarNota("Outra ideia", null, Prioridade.Baixa);

        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(outra);
            await dbContext.CommitAsync();
        }

        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            await new RepositorioNotaEmOrm(dbContext).DefinirOrdemAsync(null, [outra.Id, ideia.Id]);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(0L, (await verificacao.Notas.SingleAsync(n => n.Id == outra.Id)).PosicaoSemCategoria);
        Assert.AreEqual(1L, (await verificacao.Notas.SingleAsync(n => n.Id == ideia.Id)).PosicaoSemCategoria);
    }

    [TestMethod]
    public async Task Nota_so_com_descricao_deve_ser_salva()
    {
        Nota semTitulo = new(null, "Só a descrição", Prioridade.Media);

        await using (NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto())
        {
            dbContext.Notas.Add(semTitulo);
            await dbContext.CommitAsync();
        }

        await using NoteKeeperDbContext verificacao = BancoDeTestes.CriarContexto();

        Assert.AreEqual(string.Empty, (await verificacao.Notas.SingleAsync(n => n.Id == semTitulo.Id)).Titulo);
    }

    private static async Task<Dictionary<Guid, long>> PosicoesDaColunaAsync(Guid categoriaId)
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        List<NotaCategoria> vinculos = await new RepositorioNotaEmOrm(dbContext)
            .SelecionarPosicoesAsync(await dbContext.Notas.Select(n => n.Id).ToListAsync());

        return vinculos.Where(v => v.CategoriaId == categoriaId).ToDictionary(v => v.NotaId, v => v.Posicao);
    }

    private static async Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();

        return await new RepositorioNotaEmOrm(dbContext).SelecionarAsync(filtro);
    }

    private static async Task AlterarAsync(Guid id, Action<Nota> alteracao)
    {
        await using NoteKeeperDbContext dbContext = BancoDeTestes.CriarContexto();
        RepositorioNotaEmOrm repositorio = new(dbContext);

        Nota? nota = await repositorio.SelecionarPorIdAsync(id);
        alteracao(nota!);
        repositorio.Editar(nota!);

        await dbContext.CommitAsync();
    }

    private static Guid[] Ids(params IEnumerable<EntidadeBase> entidades)
    {
        return entidades.Select(e => e.Id).ToArray();
    }

    private static Nota CriarNota(string titulo, string? descricao, Prioridade prioridade, params Categoria[] categorias)
    {
        Thread.Sleep(5);

        return new Nota(titulo, descricao, prioridade, categorias);
    }
}
