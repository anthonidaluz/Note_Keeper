using Microsoft.AspNetCore.Mvc.Rendering;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Extensions;

public static class PrioridadeExtensions
{
    public static string Nome(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Alta => "Alta",
        Prioridade.Media => "Média",
        Prioridade.Baixa => "Baixa",
        _ => prioridade.ToString()
    };

    /// <summary>
    /// Alta → vermelho, Média → amarelo, Baixa → cinza (PRD, seção 5).
    /// </summary>
    public static string ClasseBadge(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Alta => "text-bg-danger",
        Prioridade.Media => "text-bg-warning",
        _ => "text-bg-secondary"
    };

    /// <summary>
    /// Opções da mais alta para a mais baixa, para o select do formulário.
    /// </summary>
    public static IEnumerable<SelectListItem> Opcoes() =>
        Enum.GetValues<Prioridade>()
            .OrderByDescending(p => p)
            .Select(p => new SelectListItem(p.Nome(), p.ToString()));
}