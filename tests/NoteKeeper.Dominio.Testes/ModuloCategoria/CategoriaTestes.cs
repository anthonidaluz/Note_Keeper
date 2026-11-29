using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Dominio.Testes.ModuloCategoria;

[TestClass]
public sealed class CategoriaTestes
{
    [TestMethod]
    public void Deve_ser_valida_com_titulo_correto()
    {
        Categoria categoria = new("Trabalho");

        Assert.IsEmpty(categoria.Validar());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void Deve_exigir_titulo(string? titulo)
    {
        Categoria categoria = new(titulo!);

        List<string> erros = categoria.Validar();

        Assert.HasCount(1, erros);
        Assert.AreEqual("O título é obrigatório.", erros[0]);
    }

    [TestMethod]
    public void Deve_rejeitar_titulo_menor_que_o_minimo()
    {
        Categoria categoria = new("A");

        Assert.HasCount(1, categoria.Validar());
    }

    [TestMethod]
    public void Deve_rejeitar_titulo_maior_que_o_maximo()
    {
        Categoria categoria = new(new string('a', Categoria.TamanhoMaximoTitulo + 1));

        Assert.HasCount(1, categoria.Validar());
    }

    [TestMethod]
    [DataRow(Categoria.TamanhoMinimoTitulo)]
    [DataRow(Categoria.TamanhoMaximoTitulo)]
    public void Deve_aceitar_titulo_nos_limites(int tamanho)
    {
        Categoria categoria = new(new string('a', tamanho));

        Assert.IsEmpty(categoria.Validar());
    }

    [TestMethod]
    public void Deve_remover_espacos_nas_pontas_do_titulo()
    {
        Categoria categoria = new("  Estudos  ");

        Assert.AreEqual("Estudos", categoria.Titulo);
    }

    [TestMethod]
    public void Nao_deve_contar_espacos_nas_pontas_para_o_tamanho()
    {
        Categoria categoria = new(" A ");

        Assert.HasCount(1, categoria.Validar());
    }

    [TestMethod]
    public void Atualizar_deve_alterar_titulo_e_manter_id()
    {
        Categoria categoria = new("Trabalho");
        Guid idOriginal = categoria.Id;

        categoria.Atualizar(" Pessoal ");

        Assert.AreEqual("Pessoal", categoria.Titulo);
        Assert.AreEqual(idOriginal, categoria.Id);
    }
}