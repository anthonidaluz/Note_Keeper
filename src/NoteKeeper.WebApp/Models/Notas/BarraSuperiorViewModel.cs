namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Busca da barra superior. Na lista de notas (ativas ou arquivadas) busca na própria lista e mantém
/// categoria e ordenação; em qualquer outra página, leva para a lista de notas ativas.
/// </summary>
public sealed class BarraSuperiorViewModel
{
    /// <summary>Action de destino em <c>NotasController</c>: "Index" ou "Arquivadas".</summary>
    public string Acao { get; init; } = "Index";

    public string Busca { get; init; } = string.Empty;

    /// <summary>Preservada só quando a busca acontece dentro de uma lista.</summary>
    public string Categoria { get; init; } = string.Empty;

    /// <summary>Preservada só quando a busca acontece dentro de uma lista.</summary>
    public string Ordenacao { get; init; } = string.Empty;

    public string Placeholder => Acao == "Arquivadas" ? "Buscar nas arquivadas" : "Buscar notas";

    public static BarraSuperiorViewModel Para(string? controlador, string? acao, Func<string, string> lerQuery)
    {
        bool emLista = controlador == "Notas" && acao is "Index" or "Arquivadas";

        if (!emLista)
        {
            return new BarraSuperiorViewModel();
        }

        return new BarraSuperiorViewModel
        {
            Acao = acao!,
            Busca = lerQuery("busca"),
            Categoria = lerQuery("categoria"),
            Ordenacao = lerQuery("ordenacao")
        };
    }
}
