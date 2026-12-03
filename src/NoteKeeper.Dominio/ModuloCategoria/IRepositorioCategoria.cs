using NoteKeeper.Dominio.Compartilhado;

namespace NoteKeeper.Dominio.ModuloCategoria;

public interface IRepositorioCategoria : IRepositorio<Categoria>
{
    /// <summary>
    /// Verifica se já existe uma categoria com o título informado, sem diferenciar maiúsculas/minúsculas (RN04).
    /// </summary>
    /// <param name="titulo">Título já sem espaços nas pontas.</param>
    /// <param name="idIgnorado">Id da categoria que deve ser ignorada na comparação (edição).</param>
    Task<bool> ExisteComTituloAsync(string titulo, Guid? idIgnorado = null);

    /// <summary>
    /// Seleciona as categorias cujos ids foram informados; ids inexistentes são ignorados.
    /// </summary>
    Task<List<Categoria>> SelecionarPorIdsAsync(IEnumerable<Guid> ids);

    /// <summary>
    /// Quantidade de notas ativas (não arquivadas) de cada categoria, indexada pelo id da categoria (RF04).
    /// </summary>
    Task<Dictionary<Guid, int>> ContarNotasAtivasPorCategoriaAsync();
}
