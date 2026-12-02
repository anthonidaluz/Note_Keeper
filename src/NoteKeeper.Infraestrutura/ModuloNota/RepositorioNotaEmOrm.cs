using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloNota;

public class RepositorioNotaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Nota>(contexto), IRepositorioNota
{
    public async Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        return await filtro.Aplicar(registros).ToListAsync();
    }
}