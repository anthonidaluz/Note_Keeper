using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloCategoria;

public class RepositorioCategoriaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Categoria>(contexto), IRepositorioCategoria
{
    public async Task<bool> ExisteComTituloAsync(string titulo, Guid? idIgnorado = null)
    {
        string tituloNormalizado = titulo.Trim().ToUpper();

        return await registros.AnyAsync(c =>
            c.Titulo.ToUpper() == tituloNormalizado
            && (idIgnorado == null || c.Id != idIgnorado));
    }

    public async Task<List<Categoria>> SelecionarPorIdsAsync(IEnumerable<Guid> ids)
    {
        List<Guid> listaIds = ids.Distinct().ToList();

        if (listaIds.Count == 0)
        {
            return [];
        }

        return await registros
            .Where(c => listaIds.Contains(c.Id))
            .ToListAsync();
    }

    public async Task<Dictionary<Guid, int>> ContarNotasAtivasPorCategoriaAsync()
    {
        return await registros
            .Select(c => new { c.Id, Quantidade = c.Notas.Count(n => !n.Arquivada) })
            .ToDictionaryAsync(x => x.Id, x => x.Quantidade);
    }
}
