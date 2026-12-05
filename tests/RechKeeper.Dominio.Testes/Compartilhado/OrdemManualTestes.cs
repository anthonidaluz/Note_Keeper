using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Dominio.ModuloCategoria;

namespace RechKeeper.Dominio.Testes.Compartilhado;

[TestClass]
public sealed class OrdemManualTestes
{
    private Categoria a = null!;
    private Categoria b = null!;
    private Categoria c = null!;
    private Categoria d = null!;

    [TestInitialize]
    public void Inicializar()
    {
        a = new Categoria("A");
        b = new Categoria("B");
        c = new Categoria("C");
        d = new Categoria("D");
    }

    [TestMethod]
    public void Com_todos_os_registros_deve_seguir_a_ordem_nova()
    {
        List<Categoria> resultado = OrdemManual.Reordenar([a, b, c, d], [d.Id, a.Id, c.Id, b.Id]);

        CollectionAssert.AreEqual(new[] { d, a, c, b }, resultado);
    }

    [TestMethod]
    public void Com_parte_dos_registros_deve_trocar_so_entre_as_posicoes_deles()
    {
        // O mural filtrado mostra só B e D: trocá-los não mexe em A nem em C.
        List<Categoria> resultado = OrdemManual.Reordenar([a, b, c, d], [d.Id, b.Id]);

        CollectionAssert.AreEqual(new[] { a, d, c, b }, resultado);
    }

    [TestMethod]
    public void Deve_ignorar_ids_desconhecidos_e_repetidos()
    {
        List<Categoria> resultado = OrdemManual.Reordenar([a, b, c], [Guid.NewGuid(), c.Id, c.Id, a.Id]);

        CollectionAssert.AreEqual(new[] { c, b, a }, resultado);
    }

    [TestMethod]
    public void Sem_ids_deve_manter_a_ordem()
    {
        List<Categoria> resultado = OrdemManual.Reordenar([a, b, c], []);

        CollectionAssert.AreEqual(new[] { a, b, c }, resultado);
    }
}
