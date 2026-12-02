using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.Testes.Fakes;

internal sealed class RepositorioCategoriaFake : IRepositorioCategoria
{
    public List<Categoria> Registros { get; } = [];

    /// <summary>
    /// Quantidade de notas por categoria que o fake deve informar.
    /// </summary>
    public Dictionary<Guid, int> QuantidadesNotas { get; } = [];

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
        bool existe = Registros.Any(c =>
            string.Equals(c.Titulo, titulo.Trim(), StringComparison.OrdinalIgnoreCase)
            && c.Id != idIgnorado);

        return Task.FromResult(existe);
    }

    public Task<List<Categoria>> SelecionarPorIdsAsync(IEnumerable<Guid> ids)
    {
        HashSet<Guid> conjunto = ids.ToHashSet();

        return Task.FromResult(Registros.Where(c => conjunto.Contains(c.Id)).ToList());
    }

    public Task<Dictionary<Guid, int>> ContarNotasPorCategoriaAsync(bool somenteAtivas = false)
    {
        return Task.FromResult(new Dictionary<Guid, int>(QuantidadesNotas));
    }
}