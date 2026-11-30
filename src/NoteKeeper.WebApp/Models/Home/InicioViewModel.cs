using NoteKeeper.Aplicacao.ModuloNota;

namespace NoteKeeper.WebApp.Models.Home;

public sealed class InicioViewModel
{
    public const int QuantidadeDestaques = 5;

    public int NotasAtivas { get; init; }

    public int NotasArquivadas { get; init; }

    public int Categorias { get; init; }

    public int TotalPrioridadeAlta { get; init; }

    /// <summary>Primeiras notas ativas de prioridade alta, das mais recentes para as mais antigas.</summary>
    public List<NotaDto> Destaques { get; init; } = [];
}
