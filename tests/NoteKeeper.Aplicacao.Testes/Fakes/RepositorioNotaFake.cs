using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.Testes.Fakes;

internal sealed class RepositorioNotaFake : IRepositorioNota
{
    public List<Nota> Registros { get; } = [];

    public void Cadastrar(Nota registro) => Registros.Add(registro);

    public void Editar(Nota registro) { }

    public void Excluir(Nota registro) => Registros.Remove(registro);

    public Task<Nota?> SelecionarPorIdAsync(Guid id)
    {
        return Task.FromResult(Registros.FirstOrDefault(n => n.Id == id));
    }

    public Task<List<Nota>> SelecionarTodosAsync()
    {
        return Task.FromResult(Registros.ToList());
    }

    /// <summary>
    /// Usa o mesmo <see cref="FiltroNotas.Aplicar"/> do repositório real, sobre a lista em memória.
    /// </summary>
    public Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        return Task.FromResult(filtro.Aplicar(Registros.AsQueryable()).ToList());
    }
}