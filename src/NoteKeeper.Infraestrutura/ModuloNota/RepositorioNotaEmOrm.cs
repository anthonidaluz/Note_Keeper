using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloNota;

/// <summary>
/// Notas sempre vêm com as categorias (os itens da lista já vêm junto, por serem parte da nota).
/// </summary>
public class RepositorioNotaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Nota>(contexto), IRepositorioNota
{
    public override async Task<Nota?> SelecionarPorIdAsync(Guid id)
    {
        return await registros
            .Include(n => n.Categorias)
            .AsSplitQuery()
            .FirstOrDefaultAsync(n => n.Id == id);
    }

    public override async Task<List<Nota>> SelecionarTodosAsync()
    {
        return await registros
            .Include(n => n.Categorias)
            .AsSplitQuery()
            .ToListAsync();
    }

    public async Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        IQueryable<Nota> consulta = registros
            .Include(n => n.Categorias)
            .AsSplitQuery();

        return await filtro.Aplicar(consulta).ToListAsync();
    }
}
