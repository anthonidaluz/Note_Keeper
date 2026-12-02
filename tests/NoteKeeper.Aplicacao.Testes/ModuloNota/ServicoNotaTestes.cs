using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.Aplicacao.Testes.Fakes;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.Testes.ModuloNota;

[TestClass]
public sealed class ServicoNotaTestes
{
    private RepositorioNotaFake repositorioNota = null!;
    private RepositorioCategoriaFake repositorioCategoria = null!;
    private UnitOfWorkFake unitOfWork = null!;
    private ServicoNota servico = null!;

    private Categoria trabalho = null!;
    private Categoria pessoal = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioNota = new RepositorioNotaFake();
        repositorioCategoria = new RepositorioCategoriaFake();
        unitOfWork = new UnitOfWorkFake();
        servico = new ServicoNota(repositorioNota, repositorioCategoria, unitOfWork);

        trabalho = new Categoria("Trabalho");
        pessoal = new Categoria("Pessoal");
        repositorioCategoria.Registros.AddRange([trabalho, pessoal]);
    }

    [TestMethod]
    public async Task Cadastrar_deve_salvar_nota_com_categorias()
    {
        DadosNotaDto dados = new("Reunião", "Pauta", Prioridade.Alta, [trabalho.Id, pessoal.Id]);

        Resultado<Guid> resultado = await servico.CadastrarAsync(dados);

        Assert.IsTrue(resultado.Sucesso);
        Nota nota = repositorioNota.Registros.Single();
        Assert.AreEqual(resultado.Valor, nota.Id);
        CollectionAssert.AreEquivalent(new[] { trabalho, pessoal }, nota.Categorias);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Cadastrar_deve_permitir_nota_sem_categoria()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosNotaDto("Reunião", null, Prioridade.Baixa, []));

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(repositorioNota.Registros.Single().Categorias);
    }

    [TestMethod]
    public async Task Cadastrar_deve_ignorar_categoria_repetida()
    {
        DadosNotaDto dados = new("Reunião", null, Prioridade.Baixa, [trabalho.Id, trabalho.Id]);

        Resultado<Guid> resultado = await servico.CadastrarAsync(dados);

        Assert.IsTrue(resultado.Sucesso);
        Assert.HasCount(1, repositorioNota.Registros.Single().Categorias);
    }

    [TestMethod]
    public async Task Cadastrar_deve_falhar_com_dados_invalidos()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosNotaDto("  ", null, Prioridade.Baixa, []));

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsEmpty(repositorioNota.Registros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Cadastrar_deve_falhar_com_categoria_inexistente()
    {
        DadosNotaDto dados = new("Reunião", null, Prioridade.Baixa, [trabalho.Id, Guid.NewGuid()]);

        Resultado<Guid> resultado = await servico.CadastrarAsync(dados);

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoNota.MensagemCategoriaInexistente, resultado.Erros);
        Assert.IsEmpty(repositorioNota.Registros);
    }

    [TestMethod]
    public async Task Editar_deve_alterar_dados_e_categorias()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa, [trabalho]);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.EditarAsync(
            nota.Id, new DadosNotaDto("Reunião geral", "Pauta", Prioridade.Alta, [pessoal.Id]));

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("Reunião geral", nota.Titulo);
        Assert.AreEqual(Prioridade.Alta, nota.Prioridade);
        CollectionAssert.AreEquivalent(new[] { pessoal }, nota.Categorias);
        Assert.IsNotNull(nota.DataAtualizacao);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_com_dados_invalidos_e_desfazer_alteracoes()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.EditarAsync(nota.Id, new DadosNotaDto("", null, Prioridade.Baixa, []));

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(0, unitOfWork.Commits);
        Assert.AreEqual(1, unitOfWork.Rollbacks);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_quando_nota_nao_existe()
    {
        Resultado resultado = await servico.EditarAsync(
            Guid.NewGuid(), new DadosNotaDto("Reunião", null, Prioridade.Baixa, []));

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoNota.MensagemNaoEncontrada, resultado.Erros);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_com_categoria_inexistente()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa, [trabalho]);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.EditarAsync(
            nota.Id, new DadosNotaDto("Reunião", null, Prioridade.Baixa, [Guid.NewGuid()]));

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoNota.MensagemCategoriaInexistente, resultado.Erros);
        CollectionAssert.AreEquivalent(new[] { trabalho }, nota.Categorias);
    }

    [TestMethod]
    public async Task Excluir_deve_remover_nota_e_manter_categorias()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa, [trabalho]);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.ExcluirAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(repositorioNota.Registros);
        Assert.HasCount(2, repositorioCategoria.Registros);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Excluir_deve_falhar_quando_nota_nao_existe()
    {
        Resultado resultado = await servico.ExcluirAsync(Guid.NewGuid());

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Arquivar_deve_arquivar_nota_e_salvar()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.ArquivarAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsTrue(nota.Arquivada);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Desarquivar_deve_reativar_nota_e_salvar()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.Arquivar();
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.DesarquivarAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsFalse(nota.Arquivada);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Arquivar_e_desarquivar_devem_falhar_quando_nota_nao_existe()
    {
        Resultado arquivar = await servico.ArquivarAsync(Guid.NewGuid());
        Resultado desarquivar = await servico.DesarquivarAsync(Guid.NewGuid());

        Assert.Contains(ServicoNota.MensagemNaoEncontrada, arquivar.Erros);
        Assert.Contains(ServicoNota.MensagemNaoEncontrada, desarquivar.Erros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Selecionar_deve_separar_ativas_de_arquivadas()
    {
        Nota ativa = new("Ativa", null, Prioridade.Baixa);
        Nota arquivada = new("Arquivada", null, Prioridade.Alta);
        arquivada.Arquivar();
        repositorioNota.Registros.AddRange([ativa, arquivada]);

        Resultado<List<NotaDto>> ativas = await servico.SelecionarAsync();
        Resultado<List<NotaDto>> arquivadas = await servico.SelecionarAsync(new FiltroNotas { Arquivadas = true });

        CollectionAssert.AreEqual(new[] { "Ativa" }, ativas.Valor!.Select(n => n.Titulo).ToArray());
        CollectionAssert.AreEqual(new[] { "Arquivada" }, arquivadas.Valor!.Select(n => n.Titulo).ToArray());
        Assert.IsTrue(arquivadas.Valor![0].Arquivada);
    }

    [TestMethod]
    public async Task SelecionarPorId_deve_retornar_nota_com_categorias_ordenadas()
    {
        Nota nota = new("Reunião", "Pauta", Prioridade.Media, [trabalho, pessoal]);
        repositorioNota.Registros.Add(nota);

        Resultado<NotaDto> resultado = await servico.SelecionarPorIdAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("Reunião", resultado.Valor!.Titulo);
        CollectionAssert.AreEqual(
            new[] { "Pessoal", "Trabalho" },
            resultado.Valor.Categorias.Select(c => c.Titulo).ToArray());
    }

    [TestMethod]
    public async Task Selecionar_sem_filtro_deve_ordenar_por_prioridade_e_depois_pela_mais_recente()
    {
        Nota baixa = new("Baixa", null, Prioridade.Baixa);
        Nota altaAntiga = new("Alta antiga", null, Prioridade.Alta);
        Nota media = new("Média", null, Prioridade.Media);
        Thread.Sleep(15);
        Nota altaRecente = new("Alta recente", null, Prioridade.Alta);
        repositorioNota.Registros.AddRange([baixa, altaAntiga, media, altaRecente]);

        Resultado<List<NotaDto>> resultado = await servico.SelecionarAsync();

        CollectionAssert.AreEqual(
            new[] { "Alta recente", "Alta antiga", "Média", "Baixa" },
            resultado.Valor!.Select(n => n.Titulo).ToArray());
    }

    [TestMethod]
    public async Task Selecionar_deve_aplicar_filtro_de_categoria_busca_e_ordenacao()
    {
        repositorioNota.Registros.Add(new Nota("Reunião de equipe", null, Prioridade.Alta, [trabalho]));
        Thread.Sleep(5);
        repositorioNota.Registros.Add(new Nota("Reunião com cliente", null, Prioridade.Baixa, [trabalho]));
        repositorioNota.Registros.Add(new Nota("Reunião de condomínio", null, Prioridade.Alta, [pessoal]));
        repositorioNota.Registros.Add(new Nota("Relatório", null, Prioridade.Media, [trabalho]));

        FiltroNotas filtro = new()
        {
            CategoriaId = trabalho.Id,
            Busca = "reunião",
            Ordenacao = OrdenacaoNotas.MaisRecentes
        };

        Resultado<List<NotaDto>> resultado = await servico.SelecionarAsync(filtro);

        Assert.IsTrue(resultado.Sucesso);
        CollectionAssert.AreEqual(
            new[] { "Reunião com cliente", "Reunião de equipe" },
            resultado.Valor!.Select(n => n.Titulo).ToArray());
    }

    private Nota CriarNota(string titulo, Prioridade prioridade, params Categoria[] categorias)
    {
        Nota nota = new(titulo, null, prioridade, categorias);
        repositorioNota.Registros.Add(nota);

        return nota;
    }
}
