using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.Testes.Fakes;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.Testes.ModuloCategoria;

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
        Resultado<Guid> resultado = await servico.CadastrarAsync("Trabalho");

        Assert.IsTrue(resultado.Sucesso);
        Assert.HasCount(1, repositorio.Registros);
        Assert.AreEqual(resultado.Valor, repositorio.Registros[0].Id);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Cadastrar_deve_falhar_com_titulo_invalido()
    {
        Resultado<Guid> resultado = await servico.CadastrarAsync(new string('a', Categoria.TamanhoMaximoTitulo + 1));

        Assert.IsFalse(resultado.Sucesso);
        Assert.IsEmpty(repositorio.Registros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    [DataRow("Trabalho")]
    [DataRow("TRABALHO")]
    [DataRow("  trabalho  ")]
    public async Task Cadastrar_deve_rejeitar_titulo_duplicado(string tituloDuplicado)
    {
        repositorio.Registros.Add(new Categoria("Trabalho"));

        Resultado<Guid> resultado = await servico.CadastrarAsync(tituloDuplicado);

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoCategoria.MensagemTituloDuplicado, resultado.Erros);
        Assert.HasCount(1, repositorio.Registros);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_deve_alterar_titulo()
    {
        Categoria categoria = new("Trabalho");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.EditarAsync(categoria.Id, "Pessoal");

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("Pessoal", categoria.Titulo);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Editar_deve_permitir_manter_o_proprio_titulo()
    {
        Categoria categoria = new("Trabalho");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.EditarAsync(categoria.Id, "TRABALHO");

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual("TRABALHO", categoria.Titulo);
    }

    [TestMethod]
    public async Task Editar_deve_rejeitar_titulo_de_outra_categoria()
    {
        repositorio.Registros.Add(new Categoria("Trabalho"));
        Categoria categoria = new("Pessoal");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.EditarAsync(categoria.Id, "trabalho");

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoCategoria.MensagemTituloDuplicado, resultado.Erros);
        Assert.AreEqual(0, unitOfWork.Commits);
        Assert.AreEqual(1, unitOfWork.Rollbacks);
    }

    [TestMethod]
    public async Task Editar_deve_falhar_quando_categoria_nao_existe()
    {
        Resultado resultado = await servico.EditarAsync(Guid.NewGuid(), "Pessoal");

        Assert.IsFalse(resultado.Sucesso);
        Assert.Contains(ServicoCategoria.MensagemNaoEncontrada, resultado.Erros);
    }

    [TestMethod]
    public async Task Excluir_deve_remover_categoria()
    {
        Categoria categoria = new("Trabalho");
        repositorio.Registros.Add(categoria);

        Resultado resultado = await servico.ExcluirAsync(categoria.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(repositorio.Registros);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Excluir_deve_falhar_quando_categoria_nao_existe()
    {
        Resultado resultado = await servico.ExcluirAsync(Guid.NewGuid());

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(0, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task SelecionarPorId_deve_retornar_categoria_com_quantidade_de_notas()
    {
        Categoria categoria = new("Trabalho");
        repositorio.Registros.Add(categoria);
        repositorio.QuantidadesNotas[categoria.Id] = 3;

        Resultado<CategoriaDto> resultado = await servico.SelecionarPorIdAsync(categoria.Id);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(new CategoriaDto(categoria.Id, "Trabalho", 3), resultado.Valor);
    }

    [TestMethod]
    public async Task SelecionarTodos_deve_informar_quantidade_de_notas_de_cada_categoria()
    {
        Categoria comNotas = new("Trabalho");
        Categoria semNotas = new("Pessoal");
        repositorio.Registros.AddRange([comNotas, semNotas]);
        repositorio.QuantidadesNotas[comNotas.Id] = 2;

        Resultado<List<CategoriaDto>> resultado = await servico.SelecionarTodosAsync();

        Assert.AreEqual(2, resultado.Valor!.Single(c => c.Id == comNotas.Id).QuantidadeNotas);
        Assert.AreEqual(0, resultado.Valor!.Single(c => c.Id == semNotas.Id).QuantidadeNotas);
    }

    [TestMethod]
    public async Task SelecionarTodos_deve_ordenar_pela_posicao_e_desempatar_pelo_titulo()
    {
        Categoria trabalho = new("Trabalho");
        Categoria estudos = new("estudos");
        Categoria pessoal = new("Pessoal");
        trabalho.DefinirPosicao(0);
        estudos.DefinirPosicao(1);
        pessoal.DefinirPosicao(1);
        repositorio.Registros.AddRange([pessoal, estudos, trabalho]);

        Resultado<List<CategoriaDto>> resultado = await servico.SelecionarTodosAsync();

        CollectionAssert.AreEqual(
            new[] { "Trabalho", "estudos", "Pessoal" },
            resultado.Valor!.Select(c => c.Titulo).ToArray());
    }

    [TestMethod]
    public async Task Cadastrar_deve_aceitar_varias_categorias_sem_nome()
    {
        Assert.IsTrue((await servico.CadastrarAsync("")).Sucesso);
        Assert.IsTrue((await servico.CadastrarAsync(null)).Sucesso);

        Assert.HasCount(2, repositorio.Registros);
        Assert.IsTrue(repositorio.Registros.All(c => c.Titulo.Length == 0));
    }

    [TestMethod]
    public async Task Reordenar_deve_gravar_a_posicao_de_cada_coluna()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        repositorio.Registros.AddRange([casa, trabalho]);

        Resultado resultado = await servico.ReordenarAsync([trabalho.Id, casa.Id]);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(0L, trabalho.Posicao);
        Assert.AreEqual(1L, casa.Posicao);
        Assert.AreEqual(1, unitOfWork.Commits);
    }

    [TestMethod]
    public async Task Reordenar_deve_recusar_lista_desatualizada()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        repositorio.Registros.AddRange([casa, trabalho]);

        Resultado resultado = await servico.ReordenarAsync([trabalho.Id]);

        Assert.IsFalse(resultado.Sucesso);
        Assert.AreEqual(ServicoCategoria.MensagemOrdemInvalida, resultado.Erros.Single());
        Assert.AreEqual(0, unitOfWork.Commits);
    }
}
