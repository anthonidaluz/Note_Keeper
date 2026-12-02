using Microsoft.AspNetCore.Mvc.ModelBinding;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Listagem de notas com os filtros vindos da query string:
/// <c>?categoria={id|sem}&amp;busca=texto&amp;ordenacao=Prioridade|MaisRecentes|MaisAntigas</c>.
/// </summary>
public class ListagemNotasViewModel
{
    public const string ValorSemCategoria = "sem";

    public const int TamanhoMaximoBusca = 100;

    /// <summary>
    /// Vazio = todas; <see cref="ValorSemCategoria"/> = só as sem categoria; ou o id da categoria (RF10).
    /// </summary>
    public string? Categoria { get; set; }

    public string? Busca { get; set; }

    public OrdenacaoNotas Ordenacao { get; set; } = OrdenacaoNotas.Prioridade;

    /// <summary>
    /// Definido pela action (listagem principal ou "Arquivadas"), nunca pela query string (RN08).
    /// </summary>
    [BindNever]
    public bool Arquivadas { get; set; }

    public List<NotaDto> Notas { get; set; } = [];

    public List<CategoriaDto> CategoriasDisponiveis { get; set; } = [];

    /// <summary>
    /// Indica se algum filtro (categoria ou busca) restringe a listagem.
    /// A ordenação não conta, porque não esconde notas.
    /// </summary>
    public bool PossuiFiltroAtivo
    {
        get
        {
            FiltroNotas filtro = ParaFiltro();

            return filtro.SemCategoria || filtro.CategoriaId is not null || filtro.Busca is not null;
        }
    }

    public FiltroNotas ParaFiltro()
    {
        bool semCategoria = string.Equals(Categoria, ValorSemCategoria, StringComparison.OrdinalIgnoreCase);

        Guid? categoriaId = !semCategoria && Guid.TryParse(Categoria, out Guid id) ? id : null;

        string? busca = string.IsNullOrWhiteSpace(Busca) ? null : Busca.Trim();

        if (busca?.Length > TamanhoMaximoBusca)
        {
            busca = busca[..TamanhoMaximoBusca];
        }

        return new FiltroNotas
        {
            Arquivadas = Arquivadas,
            SemCategoria = semCategoria,
            CategoriaId = categoriaId,
            Busca = busca,
            Ordenacao = Enum.IsDefined(Ordenacao) ? Ordenacao : OrdenacaoNotas.Prioridade
        };
    }
}