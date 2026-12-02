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
}