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
}