using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.Testes.ModuloNota;

[TestClass]
public sealed class FiltroNotasTestes
{
    private Nota relatorio = null!;
    private Nota mercado = null!;
    private Nota ideia = null!;
    private Nota viagem = null!;

    private List<Nota> notas = null!;

    [TestInitialize]
    public void Inicializar()
    {
        // Criadas em sequência para garantir datas de criação crescentes.
        relatorio = CriarNota("Relatório mensal", "Enviar para a diretoria", Prioridade.Alta);
        mercado = CriarNota("Mercado", "Comprar café e leite", Prioridade.Baixa);
        ideia = CriarNota("Ideia de projeto", null, Prioridade.Media);
        viagem = CriarNota("Viagem", "Reservar hotel para o RELATÓRIO anual", Prioridade.Alta);

        notas = [relatorio, mercado, ideia, viagem];
    }

    [TestMethod]
    public void Sem_criterios_deve_trazer_todas_por_prioridade_e_mais_recente_no_empate()
    {
        List<Nota> resultado = Aplicar(new FiltroNotas());

        CollectionAssert.AreEqual(new[] { viagem, relatorio, ideia, mercado }, resultado);
    }

    [TestMethod]
    [DataRow("relatório")]
    [DataRow("RELATÓRIO")]
    [DataRow("  Relatório  ")]
    public void Deve_buscar_no_titulo_e_na_descricao_sem_diferenciar_maiusculas(string busca)
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Busca = busca });

        CollectionAssert.AreEquivalent(new[] { relatorio, viagem }, resultado);
    }

    [TestMethod]
    public void Deve_buscar_so_na_descricao()
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Busca = "café" });

        CollectionAssert.AreEqual(new[] { mercado }, resultado);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void Busca_em_branco_deve_ser_ignorada(string? busca)
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Busca = busca });

        Assert.HasCount(4, resultado);
    }

    [TestMethod]
    public void Deve_ordenar_pelas_mais_recentes()
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Ordenacao = OrdenacaoNotas.MaisRecentes });

        CollectionAssert.AreEqual(new[] { viagem, ideia, mercado, relatorio }, resultado);
    }

    [TestMethod]
    public void Deve_ordenar_pelas_mais_antigas()
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Ordenacao = OrdenacaoNotas.MaisAntigas });

        CollectionAssert.AreEqual(new[] { relatorio, mercado, ideia, viagem }, resultado);
    }

    [TestMethod]
    public void Filtro_de_arquivadas_nao_deve_trazer_notas_ativas()
    {
        List<Nota> resultado = Aplicar(new FiltroNotas { Arquivadas = true });

        Assert.IsEmpty(resultado);
    }

    [TestMethod]
    public void Filtro_padrao_nao_deve_trazer_notas_arquivadas()
    {
        relatorio.Arquivar();

        List<Nota> resultado = Aplicar(new FiltroNotas());

        CollectionAssert.AreEqual(new[] { viagem, ideia, mercado }, resultado);
    }

    [TestMethod]
    public void Filtro_de_arquivadas_deve_trazer_so_as_arquivadas()
    {
        relatorio.Arquivar();
        mercado.Arquivar();

        List<Nota> resultado = Aplicar(new FiltroNotas { Arquivadas = true });

        CollectionAssert.AreEqual(new[] { relatorio, mercado }, resultado);
    }

    [TestMethod]
    public void Arquivadas_devem_aceitar_busca_e_ordenacao()
    {
        relatorio.Arquivar();
        viagem.Arquivar();
        mercado.Arquivar();

        List<Nota> resultado = Aplicar(new FiltroNotas
        {
            Arquivadas = true,
            Busca = "relatório",
            Ordenacao = OrdenacaoNotas.MaisAntigas
        });

        CollectionAssert.AreEqual(new[] { relatorio, viagem }, resultado);
    }

    [TestMethod]
    public void Ordem_personalizada_deve_seguir_a_posicao_e_por_as_novas_no_topo()
    {
        relatorio.DefinirPosicao(2);
        mercado.DefinirPosicao(1);
        ideia.DefinirPosicao(3);
        // viagem nunca foi arrastada: posição 0, como toda nota nova.

        List<Nota> resultado = Aplicar(new FiltroNotas { Ordenacao = OrdenacaoNotas.Personalizada });

        CollectionAssert.AreEqual(new[] { viagem, mercado, relatorio, ideia }, resultado);
    }

    private List<Nota> Aplicar(FiltroNotas filtro) => filtro.Aplicar(notas.AsQueryable()).ToList();

    private static Nota CriarNota(string titulo, string? descricao, Prioridade prioridade)
    {
        Thread.Sleep(5);

        return new Nota(titulo, descricao, prioridade);
    }
}