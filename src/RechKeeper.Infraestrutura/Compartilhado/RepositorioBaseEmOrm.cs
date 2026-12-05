using Microsoft.EntityFrameworkCore;
using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Infraestrutura.Orm;

namespace RechKeeper.Infraestrutura.Compartilhado;

public abstract class RepositorioBaseEmOrm<T> : IRepositorio<T> where T : EntidadeBase
{
    protected readonly RechKeeperDbContext contexto;
    protected readonly DbSet<T> registros;

    protected RepositorioBaseEmOrm(RechKeeperDbContext contexto)
    {
        this.contexto = contexto;
        registros = contexto.Set<T>();
    }

    public void Cadastrar(T registro)
    {
        registros.Add(registro);
    }

    /// <summary>
    /// Entidades já rastreadas têm as alterações detectadas pelo ChangeTracker; só anexa as desconectadas.
    /// </summary>
    public void Editar(T registro)
    {
        if (contexto.Entry(registro).State == EntityState.Detached)
        {
            registros.Update(registro);
        }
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
