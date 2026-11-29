using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloNota;

public class RepositorioNotaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Nota>(contexto), IRepositorioNota
{
    public override async Task<Nota?> SelecionarPorIdAsync(Guid id)
    {
        return await registros
            .Include(n => n.Categorias)
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public override async Task<List<Nota>> SelecionarTodosAsync()
    {
        return await registros
            .Include(n => n.Categorias)
            .AsSplitQuery()
            .ToListAsync();
    }
}