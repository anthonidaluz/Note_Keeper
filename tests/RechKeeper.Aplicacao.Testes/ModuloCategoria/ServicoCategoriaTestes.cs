using RechKeeper.Aplicacao.Compartilhado;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Aplicacao.Testes.Fakes;
using RechKeeper.Dominio.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.Aplicacao.Testes.ModuloCategoria;

[TestClass]
public sealed class ServicoCategoriaTestes
{
    private RepositorioCategoriaFake repositorio = null!;
    private UnitOfWorkFake unitOfWork = null!;
    private ServicoCategoria servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        repositorio = new RepositorioCategoriaFake();
        unitOfWork = new UnitOfWorkFake();
        servico = new ServicoCategoria(repositorio, unitOfWork);
    }

    [TestMethod]
    public async Task Cadastrar_deve_salvar_categoria_valida()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosCategoriaDto("Trabalho", Cor.Azul));

        Assert.IsTrue(resultado.Sucesso);
        Categoria categoria = repositorio.Registros.Single();
        Assert.AreEqual(resultado.Valor, categoria.Id);
        Assert.AreEqual(Cor.Azul, categoria.Cor);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Cadastrar_com_nome_invalido_nao_deve_salvar()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosCategoriaDto("a"));

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsEmpty(repositorio.Registros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    [DataRow("Trabalho")]
    [DataRow("TRABALHO")]
    [DataRow("  trabalho ")]
    public async Task Cadastrar_nome_repetido_deve_falhar_sem_diferenciar_maiusculas(string titulo)
    {
        repositorio.Registros.Add(new Categoria("Trabalho"));

        Resultado<Guid> resultado = await servico.CadastrarAsync(new DadosCategoriaDto(titulo));

        Assert.IsFalse(resultado.Sucesso);
        CollectionAssert.Contains(resultado.Erros.ToList(), ServicoCategoria.MensagemTituloDuplicado);
    }

    [TestMethod]
    public async Task Editar_pode_manter_o_proprio_nome_e_trocar_a_cor()
    {
        Categoria categoria = new("Trabalho");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.EditarAsync(categoria.Id, new DadosCategoriaDto("trabalho", Cor.Roxo));

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("trabalho", categoria.Titulo);
        Assert.AreEqual(Cor.Roxo, categoria.Cor);
    }

    [TestMethod]
    public async Task Editar_para_nome_de_outra_categoria_deve_falhar_e_desfazer()
    {
        Categoria trabalho = new("Trabalho");
        Categoria casa = new("Casa");
        repositorio.Registros.AddRange([trabalho, casa]);

        Resultado resultado = await servico.EditarAsync(casa.Id, new DadosCategoriaDto("Trabalho"));

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(1, unitOfWork.Rollbacks);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_categoria_inexistente_deve_falhar()
    {
        Resultado resultado = await servico.EditarAsync(Guid.NewGuid(), new DadosCategoriaDto("Casa"));

        CollectionAssert.AreEqual(new[] { ServicoCategoria.MensagemNaoEncontrada }, resultado.Erros.ToList());
    }

    [TestMethod]
    public async Task DefinirCor_deve_trocar_a_cor()
    {
        Categoria categoria = new("Casa");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.DefinirCorAsync(categoria.Id, Cor.Amarelo);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(Cor.Amarelo, categoria.Cor);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Excluir_deve_remover_a_categoria()
    {
        Categoria categoria = new("Casa");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.ExcluirAsync(categoria.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(repositorio.Registros);
    }

    [TestMethod]
    public async Task SelecionarTodos_deve_ordenar_por_nome_e_contar_so_notas_ativas()
    {
        Categoria trabalho = new("trabalho");
        Categoria casa = new("Casa");
        repositorio.Registros.AddRange([trabalho, casa]);

        Nota arquivada = new("Antiga", null, Prioridade.Baixa, categorias: [trabalho]);
        arquivada.Arquivar();
        repositorio.Notas.AddRange([
            new Nota("Relatório", null, Prioridade.Alta, categorias: [trabalho]),
            new Nota("Planilha", null, Prioridade.Media, categorias: [trabalho, casa]),
            arquivada
        ]);

        List<CategoriaDto> categorias = (await servico.SelecionarTodosAsync()).Valor!;

        CollectionAssert.AreEqual(new[] { "Casa", "trabalho" }, categorias.Select(c => c.Titulo).ToArray());
        CollectionAssert.AreEqual(new[] { 1, 2 }, categorias.Select(c => c.QuantidadeNotas).ToArray());
    }

    [TestMethod]
    public async Task Cadastrar_deve_por_a_categoria_nova_no_fim_da_ordem()
    {
        Categoria existente = new("Zebra");
        existente.DefinirPosicao(5);
        repositorio.Registros.Add(existente);

        await servico.CadastrarAsync(new DadosCategoriaDto("Abacate", Cor.Padrao));

        Assert.AreEqual(6, repositorio.Registros.Single(c => c.Titulo == "Abacate").Posicao);
    }

    [TestMethod]
    public async Task Reordenar_deve_definir_a_ordem_da_listagem()
    {
        Categoria casa = new("Casa");
        Categoria estudos = new("Estudos");
        Categoria trabalho = new("Trabalho");
        repositorio.Registros.AddRange([casa, estudos, trabalho]);

        Resultado resultado = await servico.ReordenarAsync([trabalho.Id, casa.Id, estudos.Id]);
        List<CategoriaDto> categorias = (await servico.SelecionarTodosAsync()).Valor!;

        Assert.IsTrue(resultado.Sucesso);
        CollectionAssert.AreEqual(new[] { "Trabalho", "Casa", "Estudos" }, categorias.Select(c => c.Titulo).ToArray());
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task SelecionarTodos_deve_trazer_as_notas_ativas_mais_recentes_de_cada_categoria()
    {
        Categoria trabalho = new("Trabalho");
        Categoria vazia = new("Vazia");
        repositorio.Registros.AddRange([trabalho, vazia]);

        Nota arquivada = new("Arquivada", null, Prioridade.Baixa, categorias: [trabalho]);
        arquivada.Arquivar();
        repositorio.Notas.Add(arquivada);

        for (int i = 1; i <= ServicoCategoria.QuantidadeNotasRecentes + 1; i++)
        {
            repositorio.Notas.Add(new Nota($"Nota {i}", null, Prioridade.Media, categorias: [trabalho]));
        }

        List<CategoriaDto> categorias = (await servico.SelecionarTodosAsync()).Valor!;

        CategoriaDto comNotas = categorias.Single(c => c.Id == trabalho.Id);
        Assert.HasCount(ServicoCategoria.QuantidadeNotasRecentes, comNotas.NotasRecentes);
        Assert.IsFalse(comNotas.NotasRecentes.Any(n => n.Titulo == "Arquivada"));
        Assert.IsEmpty(categorias.Single(c => c.Id == vazia.Id).NotasRecentes);
    }
}
