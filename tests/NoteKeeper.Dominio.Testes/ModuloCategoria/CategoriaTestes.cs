using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.Testes.ModuloCategoria;

[TestClass]
public sealed class CategoriaTestes
{
    [TestMethod]
    public void Categoria_com_nome_e_cor_deve_ser_valida()
    {
        Categoria categoria = new("Trabalho", Cor.Azul);

        Assert.IsEmpty(categoria.Validar());
        Assert.AreEqual("Trabalho", categoria.Titulo);
        Assert.AreEqual(Cor.Azul, categoria.Cor);
        Assert.AreNotEqual(default, categoria.DataCriacao);
    }

    [TestMethod]
    public void Nome_deve_ser_salvo_sem_espacos_nas_pontas()
    {
        Categoria categoria = new("  Casa  ");

        Assert.AreEqual("Casa", categoria.Titulo);
        Assert.AreEqual(Cor.Padrao, categoria.Cor);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void Nome_vazio_deve_ser_invalido(string? titulo)
    {
        List<string> erros = new Categoria(titulo).Validar();

        CollectionAssert.Contains(erros, "O nome da categoria é obrigatório.");
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(51)]
    public void Nome_fora_dos_limites_deve_ser_invalido(int tamanho)
    {
        List<string> erros = new Categoria(new string('a', tamanho)).Validar();

        CollectionAssert.Contains(erros, "O nome da categoria deve ter entre 2 e 50 caracteres.");
    }

    [TestMethod]
    [DataRow(2)]
    [DataRow(50)]
    public void Nome_nos_limites_deve_ser_valido(int tamanho)
    {
        Assert.IsEmpty(new Categoria(new string('a', tamanho)).Validar());
    }

    [TestMethod]
    public void Cor_inexistente_deve_ser_invalida()
    {
        List<string> erros = new Categoria("Casa", (Cor)99).Validar();

        CollectionAssert.Contains(erros, "A cor informada é inválida.");
    }

    [TestMethod]
    public void Atualizar_e_DefinirCor_devem_trocar_os_dados()
    {
        Categoria categoria = new("Casa");

        categoria.Atualizar(" Família ", Cor.Verde);
        Assert.AreEqual("Família", categoria.Titulo);
        Assert.AreEqual(Cor.Verde, categoria.Cor);

        categoria.DefinirCor(Cor.Rosa);
        Assert.AreEqual(Cor.Rosa, categoria.Cor);
    }
}
