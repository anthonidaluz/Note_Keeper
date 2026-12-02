using NoteKeeper.Aplicacao.ModuloNota;

namespace NoteKeeper.WebApp.Extensions;

/// <summary>
/// Texto de exibição para o título opcional da nota (RN01).
/// </summary>
public static class ExibicaoExtensions
{
    public const string NotaSemTitulo = "Sem título";

    private const int TamanhoResumo = 60;

    /// <summary>
    /// O título da nota; sem título, o início da descrição; sem os dois, "Sem título".
    /// </summary>
    public static string TituloExibicao(this NotaDto nota) => TituloNota(nota.Titulo, nota.Descricao);

    public static string TituloNota(string? titulo, string? descricao)
    {
        if (!string.IsNullOrWhiteSpace(titulo))
        {
            return titulo.Trim();
        }

        if (string.IsNullOrWhiteSpace(descricao))
        {
            return NotaSemTitulo;
        }

        string linha = descricao.Trim().Split('\n')[0].Trim();

        return linha.Length <= TamanhoResumo ? linha : $"{linha[..TamanhoResumo].TrimEnd()}…";
    }

    /// <summary>
    /// A nota não tem título próprio: a interface mostra um texto derivado (estilo atenuado).
    /// </summary>
    public static bool SemTituloProprio(this NotaDto nota) => string.IsNullOrWhiteSpace(nota.Titulo);
}
