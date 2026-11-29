using NoteKeeper.Dominio.Compartilhado;

namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// As consultas de <see cref="Nota"/> sempre carregam as categorias vinculadas.
/// </summary>
public interface IRepositorioNota : IRepositorio<Nota>;