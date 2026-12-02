using NoteKeeper.Dominio.Compartilhado;

namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// As consultas de <see cref="Nota"/> sempre carregam as categorias vinculadas.
/// </summary>
public interface IRepositorioNota : IRepositorio<Nota>
{
    /// <summary>
    /// Seleciona as notas que atendem ao filtro, já ordenadas.
    /// </summary>
    Task<List<Nota>> SelecionarAsync(FiltroNotas filtro);

    /// <summary>
    /// Posições das notas informadas em cada coluna de categoria (vínculos nota–categoria).
    /// </summary>
    Task<List<NotaCategoria>> SelecionarPosicoesAsync(IEnumerable<Guid> notasIds);

    /// <summary>
    /// Regrava a ordem de uma coluna do quadro: a nota de <paramref name="notasIds"/>[i] fica na posição i.
    /// <paramref name="categoriaId"/> <c>null</c> é a coluna "Sem categoria". Ids que não estão na coluna
    /// são ignorados; vínculos ainda não salvos na unidade de trabalho atual também são considerados.
    /// </summary>
    Task DefinirOrdemAsync(Guid? categoriaId, IReadOnlyList<Guid> notasIds);
}