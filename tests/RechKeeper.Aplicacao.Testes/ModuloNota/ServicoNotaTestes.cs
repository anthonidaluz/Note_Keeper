using RechKeeper.Aplicacao.Compartilhado;
using RechKeeper.Aplicacao.ModuloNota;
using RechKeeper.Aplicacao.Testes.Fakes;
using RechKeeper.Dominio.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.Aplicacao.Testes.ModuloNota;

[TestClass]
public sealed class ServicoNotaTestes
{
    private RepositorioNotaFake repositorioNota = null!;
    private RepositorioCategoriaFake repositorioCategoria = null!;
    private UnitOfWorkFake unitOfWork = null!;
    private ServicoNota servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorioNota = new RepositorioNotaFake();
        repositorioCategoria = new RepositorioCategoriaFake();
        unitOfWork = new UnitOfWorkFake();
        servico = new ServicoNota(repositorioNota, repositorioCategoria, unitOfWork);
    }

    [TestMethod]
    public async Task Cadastrar_deve_vincular_as_categorias_escolhidas_e_ignorar_as_inexistentes()
    {
        Categoria trabalho = new("Trabalho");
        Categoria casa = new("Casa");
        repositorioCategoria.Registros.AddRange([trabalho, casa]);

        await servico.CadastrarAsync(new DadosNotaDto("Reunião", null, Prioridade.Alta,
            CategoriaIds: [trabalho.Id, Guid.NewGuid()]));

        CollectionAssert.AreEqual(new[] { trabalho }, repositorioNota.Registros.Single().Categorias);
    }

    [TestMethod]
    public async Task Editar_sem_informar_categorias_deve_manter_as_atuais()
    {
        Categoria trabalho = new("Trabalho");
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho]);
        repositorioNota.Registros.Add(nota);

        await servico.EditarAsync(nota.Id, new DadosNotaDto("Reunião geral", null, Prioridade.Alta));

        CollectionAssert.AreEqual(new[] { trabalho }, nota.Categorias);
    }

    [TestMethod]
    public async Task Editar_com_lista_vazia_deve_tirar_as_categorias()
    {
        Categoria trabalho = new("Trabalho");
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho]);
        repositorioNota.Registros.Add(nota);

        await servico.EditarAsync(nota.Id, new DadosNotaDto("Reunião", null, Prioridade.Media, CategoriaIds: []));

        Assert.IsEmpty(nota.Categorias);
    }

    [TestMethod]
    public async Task SelecionarPorId_deve_trazer_as_categorias_em_ordem_alfabetica()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [new Categoria("Trabalho", Cor.Azul), new Categoria("casa")]);
        repositorioNota.Registros.Add(nota);

        NotaDto dto = (await servico.SelecionarPorIdAsync(nota.Id)).Valor!;

        CollectionAssert.AreEqual(new[] { "casa", "Trabalho" }, dto.Categorias.Select(c => c.Titulo).ToArray());
        Assert.AreEqual(Cor.Azul, dto.Categorias[1].Cor);
    }

    [TestMethod]
    public async Task Cadastrar_deve_salvar_nota_valida()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosNotaDto("Reunião", "Pauta", Prioridade.Alta));

        Assert.IsTrue(resultado.Sucesso);
        Nota nota = repositorioNota.Registros.Single();
        Assert.AreEqual(resultado.Valor, nota.Id);
        Assert.AreEqual("Pauta", nota.Descricao);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Cadastrar_deve_aceitar_nota_so_com_descricao()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosNotaDto(null, "Comprar pão", Prioridade.Baixa));

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(string.Empty, repositorioNota.Registros.Single().Titulo);
    }

    [TestMethod]
    public async Task Cadastrar_deve_falhar_com_dados_invalidos()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosNotaDto("  ", null, Prioridade.Baixa));

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsEmpty(repositorioNota.Registros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_deve_alterar_dados()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.EditarAsync(
            nota.Id, new DadosNotaDto("Reunião geral", "Pauta", Prioridade.Alta));

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("Reunião geral", nota.Titulo);
        Assert.AreEqual(Prioridade.Alta, nota.Prioridade);
        Assert.IsNotNull(nota.DataAtualizacao);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_com_dados_invalidos_e_desfazer_alteracoes()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.EditarAsync(nota.Id, new DadosNotaDto("", null, Prioridade.Baixa));

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(0, unitOfWork.Commits);
        Assert.AreEqual(1, unitOfWork.Rollbacks);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_quando_nota_nao_existe()
    {
        Resultado resultado = await servico.EditarAsync(
            Guid.NewGuid(), new DadosNotaDto("Reunião", null, Prioridade.Baixa));

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoNota.MensagemNaoEncontrada, resultado.Erros);
    }

    [TestMethod]
    public async Task Excluir_deve_remover_nota()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.ExcluirAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(repositorioNota.Registros);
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
    public async Task Reordenar_deve_mover_so_as_notas_enviadas_e_numerar_todas()
    {
        Nota a = new("A", null, Prioridade.Baixa);
        Nota b = new("B", null, Prioridade.Baixa);
        Nota c = new("C", null, Prioridade.Baixa);
        a.DefinirPosicao(0);
        b.DefinirPosicao(1);
        c.DefinirPosicao(2);
        repositorioNota.Registros.AddRange([a, b, c]);

        // O mural filtrado mostrava só A e C; o usuário pôs C antes de A.
        Resultado resultado = await servico.ReordenarAsync([c.Id, a.Id]);

        Assert.IsTrue(resultado.Sucesso);
        CollectionAssert.AreEqual(new[] { 2, 1, 0 }, new[] { a.Posicao, b.Posicao, c.Posicao });
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Fixar_e_desafixar_devem_alterar_a_nota_e_salvar()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        repositorioNota.Registros.Add(nota);

        Resultado fixar = await servico.FixarAsync(nota.Id);
        bool fixadaDepoisDeFixar = nota.Fixada;
        Resultado desafixar = await servico.DesafixarAsync(nota.Id);

        Assert.IsTrue(fixar.Sucesso);
        Assert.IsTrue(desafixar.Sucesso);
        Assert.IsTrue(fixadaDepoisDeFixar);
        Assert.IsFalse(nota.Fixada);
        Assert.AreEqual(2, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Fixar_nota_arquivada_deve_falhar_sem_salvar()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.Arquivar();
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.FixarAsync(nota.Id);

        Assert.Contains(ServicoNota.MensagemFixarArquivada, resultado.Erros);
        Assert.IsFalse(nota.Fixada);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Fixar_deve_falhar_quando_nota_nao_existe()
    {
        Resultado resultado = await servico.FixarAsync(Guid.NewGuid());

        Assert.Contains(ServicoNota.MensagemNaoEncontrada, resultado.Erros);
    }

    [TestMethod]
    public async Task Selecionar_deve_informar_se_a_nota_esta_fixada()
    {
        Nota fixada = new("Fixada", null, Prioridade.Baixa);
        fixada.DefinirFixacao(true);
        repositorioNota.Registros.AddRange([fixada, new Nota("Solta", null, Prioridade.Baixa)]);

        List<NotaDto> notas = (await servico.SelecionarAsync()).Valor!;

        Assert.IsTrue(notas.Single(n => n.Titulo == "Fixada").Fixada);
        Assert.IsFalse(notas.Single(n => n.Titulo == "Solta").Fixada);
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
    public async Task SelecionarPorId_deve_retornar_nota()
    {
        Nota nota = new("Reunião", "Pauta", Prioridade.Media);
        repositorioNota.Registros.Add(nota);

        Resultado<NotaDto> resultado = await servico.SelecionarPorIdAsync(nota.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("Reunião", resultado.Valor!.Titulo);
        Assert.AreEqual("Pauta", resultado.Valor.Descricao);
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
    public async Task Selecionar_deve_aplicar_busca_e_ordenacao()
    {
        repositorioNota.Registros.Add(new Nota("Reunião de equipe", null, Prioridade.Alta));
        Thread.Sleep(5);
        repositorioNota.Registros.Add(new Nota("Reunião com cliente", null, Prioridade.Baixa));
        repositorioNota.Registros.Add(new Nota("Relatório", null, Prioridade.Media));

        FiltroNotas filtro = new()
        {
            Busca = "reunião",
            Ordenacao = OrdenacaoNotas.MaisRecentes
        };

        Resultado<List<NotaDto>> resultado = await servico.SelecionarAsync(filtro);

        Assert.IsTrue(resultado.Sucesso);
        CollectionAssert.AreEqual(
            new[] { "Reunião com cliente", "Reunião de equipe" },
            resultado.Valor!.Select(n => n.Titulo).ToArray());
    }

    [TestMethod]
    public async Task Cadastrar_deve_salvar_cor_e_lista()
    {
        DadosNotaDto dados = new(null, null, Prioridade.Media, Cor.Azul, [new(null, "Pão"), new(null, "Leite")]);

        Resultado<Guid> resultado = await servico.CadastrarAsync(dados);

        Assert.IsTrue(resultado.Sucesso);
        Nota nota = repositorioNota.Registros.Single();
        Assert.AreEqual(Cor.Azul, nota.Cor);
        Assert.HasCount(2, nota.Itens);
    }

    [TestMethod]
    public async Task SelecionarPorId_deve_trazer_os_itens_na_ordem()
    {
        Resultado<Guid> cadastro = await servico.CadastrarAsync(
            new DadosNotaDto("Mercado", null, Prioridade.Baixa, Itens: [new(null, "Pão"), new(null, "Leite"), new(null, "Café")]));

        NotaDto nota = (await servico.SelecionarPorIdAsync(cadastro.Valor)).Valor!;

        CollectionAssert.AreEqual(new[] { "Pão", "Leite", "Café" }, nota.Itens.Select(i => i.Texto).ToArray());
    }

    [TestMethod]
    public async Task DefinirCor_deve_salvar_a_cor()
    {
        Nota nota = new("Reunião", null, Prioridade.Media);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.DefinirCorAsync(nota.Id, Cor.Rosa);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(Cor.Rosa, nota.Cor);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task DefinirCor_deve_falhar_com_cor_invalida()
    {
        Nota nota = new("Reunião", null, Prioridade.Media);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.DefinirCorAsync(nota.Id, (Cor)99);

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task AlternarItem_deve_marcar_o_item()
    {
        Nota nota = new(null, null, Prioridade.Media, itens: [new(null, "Pão")]);
        repositorioNota.Registros.Add(nota);
        ItemChecklist item = nota.Itens.Single();

        Resultado resultado = await servico.AlternarItemAsync(nota.Id, item.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsTrue(item.Concluido);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task AlternarItem_deve_falhar_com_item_inexistente()
    {
        Nota nota = new(null, null, Prioridade.Media, itens: [new(null, "Pão")]);
        repositorioNota.Registros.Add(nota);

        Resultado resultado = await servico.AlternarItemAsync(nota.Id, Guid.NewGuid());

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(ServicoNota.MensagemItemNaoEncontrado, resultado.Erros.Single());
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task AlternarItem_deve_falhar_com_nota_inexistente()
    {
        Resultado resultado = await servico.AlternarItemAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.AreEqual(ServicoNota.MensagemNaoEncontrada, resultado.Erros.Single());
    }
}
