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
    /// Classe CSS da cor da prioridade: Alta → vermelho, Média → amarelo, Baixa → cinza (PRD, seção 5).
    /// </summary>
    public static string Classe(this Prioridade prioridade) => prioridade switch
    {
        Prioridade.Alta => "prioridade-alta",
        Prioridade.Media => "prioridade-media",
        _ => "prioridade-baixa"
    };

    /// <summary>
    /// Prioridades da mais alta para a mais baixa, para as opções do formulário.
    /// </summary>
    public static IEnumerable<Prioridade> Opcoes() =>
        Enum.GetValues<Prioridade>().OrderByDescending(p => p);
}
