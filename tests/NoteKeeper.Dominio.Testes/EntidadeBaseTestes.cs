using NoteKeeper.Dominio.Compartilhado;

namespace NoteKeeper.Dominio.Testes;

[TestClass]
public sealed class EntidadeBaseTestes
{
    [TestMethod]
    public void Deve_gerar_id_ao_criar_entidade()
    {
        EntidadeFake entidade = new();

        Assert.AreNotEqual(Guid.Empty, entidade.Id);
    }

    [TestMethod]
    public void Deve_gerar_ids_diferentes_para_entidades_diferentes()
    {
        EntidadeFake primeira = new();
        EntidadeFake segunda = new();

        Assert.AreNotEqual(primeira.Id, segunda.Id);
    }

    private sealed class EntidadeFake : EntidadeBase
    {
        public override List<string> Validar() => [];
    }
}
