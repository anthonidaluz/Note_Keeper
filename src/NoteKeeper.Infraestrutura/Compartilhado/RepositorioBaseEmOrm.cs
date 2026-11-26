using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.Compartilhado;

public abstract class RepositorioBaseEmOrm<T> : IRepositorio<T> where T : EntidadeBase
{
    protected readonly DbSet<T> registros;

    protected RepositorioBaseEmOrm(NoteKeeperDbContext contexto)
    {
        registros = contexto.Set<T>();
    }

    public void Cadastrar(T registro)
    {
        registros.Add(registro);
    }

    public void Editar(T registro)
    {
        registros.Update(registro);
    }

    public void Excluir(T registro)
    {
        registros.Remove(registro);
    }

    public virtual async Task<T?> SelecionarPorIdAsync(Guid id)
    {
        return await registros.FirstOrDefaultAsync(r => r.Id == id);
    }

    public virtual async Task<List<T>> SelecionarTodosAsync()
    {
        return await registros.ToListAsync();
    }
}
