using NoteKeeper.Aplicacao.Compartilhado;

namespace NoteKeeper.Aplicacao.Testes;

[TestClass]
public sealed class ResultadoTestes
{
    [TestMethod]
    public void Ok_deve_indicar_sucesso_sem_erros()
    {
        Resultado resultado = Resultado.Ok();

        Assert.IsTrue(resultado.Sucesso);
        Assert.IsEmpty(resultado.Erros);
    }

    [TestMethod]
    public void Falha_deve_indicar_insucesso_com_erros()
    {
        Resultado resultado = Resultado.Falha("O título é obrigatório.");

        Assert.IsFalse(resultado.Sucesso);
        Assert.HasCount(1, resultado.Erros);
    }

    [TestMethod]
    public void Ok_com_valor_deve_expor_valor()
    {
        Resultado<int> resultado = Resultado.Ok(42);

        Assert.IsTrue(resultado.Sucesso);
        Assert.AreEqual(42, resultado.Valor);
    }
}
