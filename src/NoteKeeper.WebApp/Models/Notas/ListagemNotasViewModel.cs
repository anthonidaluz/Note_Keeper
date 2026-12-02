using Microsoft.AspNetCore.Mvc.ModelBinding;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Listagem de notas com os filtros vindos da query string:
/// <c>?busca=texto&amp;ordenacao=Prioridade|MaisRecentes|MaisAntigas</c>.
/// </summary>
public class ListagemNotasViewModel
{
    public const int TamanhoMaximoBusca = 100;

    public string? Busca { get; set; }

    public OrdenacaoNotas Ordenacao { get; set; } = OrdenacaoNotas.Prioridade;

    /// <summary>
    /// Definido pela action (listagem principal ou "Arquivadas"), nunca pela query string (RN08).
    /// </summary>
    [BindNever]
    public bool Arquivadas { get; set; }

    public List<NotaDto> Notas { get; set; } = [];

    /// <summary>
    /// Indica se a busca restringe a listagem.
    /// A ordenação não conta, porque não esconde notas.
    /// </summary>
    public bool PossuiFiltroAtivo
    {
        get
        {
            return ParaFiltro().Busca is not null;
        }
    }

    public FiltroNotas ParaFiltro()
    {
        string? busca = string.IsNullOrWhiteSpace(Busca) ? null : Busca.Trim();

        if (busca?.Length > TamanhoMaximoBusca)
        {
            busca = busca[..TamanhoMaximoBusca];
        }

        return new FiltroNotas
        {
            Arquivadas = Arquivadas,
            Busca = busca,
            Ordenacao = Enum.IsDefined(Ordenacao) ? Ordenacao : OrdenacaoNotas.Prioridade
        };
    }
}