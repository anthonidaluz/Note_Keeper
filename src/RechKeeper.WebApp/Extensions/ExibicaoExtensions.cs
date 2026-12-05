using RechKeeper.Aplicacao.ModuloNota;

namespace RechKeeper.WebApp.Extensions;

/// <summary>
/// Texto de exibição para o título opcional da nota (RN01).
/// </summary>
public static class ExibicaoExtensions
{
    public const string NotaSemTitulo = "Sem título";

    private const int TamanhoResumo = 60;

    /// <summary>
    /// O título da nota; sem título, o início da descrição; sem os dois, o primeiro item da lista;
    /// sem nada disso, "Sem título".
    /// </summary>
    public static string TituloExibicao(this NotaDto nota) =>
        TituloNota(nota.Titulo, nota.Descricao, nota.Itens.FirstOrDefault()?.Texto);

    public static string TituloNota(string? titulo, string? descricao, string? primeiroItem = null)
    {
        if (!string.IsNullOrWhiteSpace(titulo))
        {
            return titulo.Trim();
        }

        if (!string.IsNullOrWhiteSpace(descricao))
        {
            return Resumir(descricao);
        }

        return string.IsNullOrWhiteSpace(primeiroItem) ? NotaSemTitulo : Resumir(primeiroItem);
    }

    /// <summary>
    /// A nota não tem título próprio: a interface mostra um texto derivado (estilo atenuado).
    /// </summary>
    public static bool SemTituloProprio(this NotaDto nota) => string.IsNullOrWhiteSpace(nota.Titulo);

    /// <summary>
    /// Só uma lista, sem título nem descrição: o cartão mostra a lista e esconde o título derivado.
    /// </summary>
    public static bool SoLista(this NotaDto nota) =>
        nota.SemTituloProprio() && nota.Descricao is null && nota.Itens.Count > 0;

    private static string Resumir(string texto)
    {
        string linha = texto.Trim().Split('\n')[0].Trim();

        return linha.Length <= TamanhoResumo ? linha : $"{linha[..TamanhoResumo].TrimEnd()}…";
    }
}
