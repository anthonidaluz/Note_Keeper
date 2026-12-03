using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.Testes.Fakes;

internal sealed class RepositorioCategoriaFake : IRepositorioCategoria
{
    public List<Categoria> Registros { get; } = [];

    /// <summary>
    /// Notas vinculadas, para simular a contagem feita pelo banco.
    /// </summary>
    public List<NoteKeeper.Dominio.ModuloNota.Nota> Notas { get; } = [];

    public void Cadastrar(Categoria registro) => Registros.Add(registro);

    public void Editar(Categoria registro) { }

    public void Excluir(Categoria registro) => Registros.Remove(registro);

    public Task<Categoria?> SelecionarPorIdAsync(Guid id)
    {
        return Task.FromResult(Registros.FirstOrDefault(c => c.Id == id));
    }

    public Task<List<Categoria>> SelecionarTodosAsync()
    {
        return Task.FromResult(Registros.ToList());
    }

    public Task<bool> ExisteComTituloAsync(string titulo, Guid? idIgnorado = null)
    {
        return Task.FromResult(Registros.Any(c =>
            string.Equals(c.Titulo, titulo.Trim(), StringComparison.OrdinalIgnoreCase) && c.Id != idIgnorado));
    }

    public Task<List<Categoria>> SelecionarPorIdsAsync(IEnumerable<Guid> ids)
    {
        return Task.FromResult(Registros.Where(c => ids.Contains(c.Id)).ToList());
    }

    public Task<Dictionary<Guid, int>> ContarNotasAtivasPorCategoriaAsync()
    {
        return Task.FromResult(Registros.ToDictionary(
            c => c.Id,
            c => Notas.Count(n => !n.Arquivada && n.Categorias.Any(nc => nc.Id == c.Id))));
    }
}
