using Microsoft.EntityFrameworkCore;
using RechKeeper.Dominio.ModuloCategoria;
using RechKeeper.Infraestrutura.Compartilhado;
using RechKeeper.Infraestrutura.Orm;

namespace RechKeeper.Infraestrutura.ModuloCategoria;

public class RepositorioCategoriaEmOrm(RechKeeperDbContext contexto)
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

    public async Task<Dictionary<Guid, List<ResumoNota>>> SelecionarNotasRecentesPorCategoriaAsync(int quantidade)
    {
        var categorias = await registros
            .Select(c => new
            {
                c.Id,
                Notas = c.Notas
                    .Where(n => !n.Arquivada)
                    .OrderByDescending(n => n.DataCriacao)
                    .Take(quantidade)
                    .Select(n => new
                    {
                        n.Id,
                        n.Titulo,
                        n.Descricao,
                        PrimeiroItem = n.Itens.OrderBy(i => i.Ordem).Select(i => i.Texto).FirstOrDefault()
                    })
                    .ToList()
            })
            .AsSplitQuery()
            .ToListAsync();

        return categorias.Where(c => c.Notas.Count > 0).ToDictionary(
            c => c.Id,
            c => c.Notas.Select(n => new ResumoNota(n.Id, n.Titulo, n.Descricao, n.PrimeiroItem)).ToList());
    }
}
