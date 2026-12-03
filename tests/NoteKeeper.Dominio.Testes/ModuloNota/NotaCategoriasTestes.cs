using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.Testes.ModuloNota;

[TestClass]
public sealed class NotaCategoriasTestes
{
    private readonly Categoria trabalho = new("Trabalho");
    private readonly Categoria casa = new("Casa");
    private readonly Categoria estudos = new("Estudos");

    [TestMethod]
    public void Nota_sem_categorias_deve_ser_valida()
    {
        Nota nota = new("Reunião", null, Prioridade.Media);

        Assert.IsEmpty(nota.Categorias);
        Assert.IsEmpty(nota.Validar());
    }

    [TestMethod]
    public void Nota_nao_deve_repetir_a_mesma_categoria()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho, casa, trabalho]);

        CollectionAssert.AreEquivalent(new[] { trabalho, casa }, nota.Categorias);
    }

    [TestMethod]
    public void Atualizar_deve_substituir_as_categorias_mantendo_as_que_continuam()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho, casa]);

        nota.Atualizar("Reunião", null, Prioridade.Media, categorias: [casa, estudos]);

        CollectionAssert.AreEquivalent(new[] { casa, estudos }, nota.Categorias);
    }

    [TestMethod]
    public void Atualizar_sem_categorias_deve_manter_as_atuais()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho]);

        nota.Atualizar("Reunião geral", null, Prioridade.Alta);

        CollectionAssert.AreEqual(new[] { trabalho }, nota.Categorias);
    }

    [TestMethod]
    public void Atualizar_com_lista_vazia_deve_tirar_todas_as_categorias()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, categorias: [trabalho, casa]);

        nota.Atualizar("Reunião", null, Prioridade.Media, categorias: []);

        Assert.IsEmpty(nota.Categorias);
    }

    [TestMethod]
    public void Filtro_por_categoria_deve_trazer_so_as_notas_dela()
    {
        Nota relatorio = new("Relatório", null, Prioridade.Alta, categorias: [trabalho]);
        Nota mercado = new("Mercado", null, Prioridade.Baixa, categorias: [casa]);
        Nota planilha = new("Planilha", null, Prioridade.Media, categorias: [trabalho, casa]);
        Nota solta = new("Ideia", null, Prioridade.Media);

        List<Nota> resultado = new FiltroNotas { CategoriaId = trabalho.Id }
            .Aplicar(new[] { relatorio, mercado, planilha, solta }.AsQueryable())
            .ToList();

        CollectionAssert.AreEquivalent(new[] { relatorio, planilha }, resultado);
    }

    [TestMethod]
    public void Filtro_por_categoria_deve_respeitar_o_arquivamento()
    {
        Nota ativa = new("Ativa", null, Prioridade.Media, categorias: [trabalho]);
        Nota arquivada = new("Arquivada", null, Prioridade.Media, categorias: [trabalho]);
        arquivada.Arquivar();

        List<Nota> resultado = new FiltroNotas { CategoriaId = trabalho.Id, Arquivadas = true }
            .Aplicar(new[] { ativa, arquivada }.AsQueryable())
            .ToList();

        CollectionAssert.AreEqual(new[] { arquivada }, resultado);
    }
}
