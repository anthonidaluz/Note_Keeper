using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.Compartilhado;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura.ModuloNota;

public class RepositorioNotaEmOrm(NoteKeeperDbContext contexto)
    : RepositorioBaseEmOrm<Nota>(contexto), IRepositorioNota
{
    private readonly DbSet<NotaCategoria> vinculos = contexto.Set<NotaCategoria>();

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

    public async Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        IQueryable<Nota> consulta = registros
            .Include(n => n.Categorias)
            .AsSplitQuery();

        return await filtro.Aplicar(consulta).ToListAsync();
    }

    public async Task<List<NotaCategoria>> SelecionarPosicoesAsync(IEnumerable<Guid> notasIds)
    {
        List<Guid> ids = notasIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return [];
        }

        return await vinculos
            .AsNoTracking()
            .Where(v => ids.Contains(v.NotaId))
            .ToListAsync();
    }

    public async Task DefinirOrdemAsync(Guid? categoriaId, IReadOnlyList<Guid> notasIds)
    {
        Dictionary<Guid, int> posicoes = notasIds
            .Distinct()
            .Select((id, indice) => (id, indice))
            .ToDictionary(x => x.id, x => x.indice);

        if (posicoes.Count == 0)
        {
            return;
        }

        List<Guid> ids = posicoes.Keys.ToList();

        if (categoriaId is null)
        {
            // Coluna "Sem categoria": a posição fica na própria nota (ids que têm categoria não usam esse valor).
            List<Nota> notas = await registros.Where(n => ids.Contains(n.Id)).ToListAsync();

            foreach (Nota nota in notas)
            {
                nota.DefinirPosicaoSemCategoria(posicoes[nota.Id]);
            }

            return;
        }

        // Carrega os vínculos salvos da coluna e soma os ainda não salvos (ex.: a nota que acabou de chegar).
        await vinculos
            .Where(v => v.CategoriaId == categoriaId && ids.Contains(v.NotaId))
            .LoadAsync();

        IEnumerable<NotaCategoria> daColuna = contexto.ChangeTracker
            .Entries<NotaCategoria>()
            .Where(e => e.State != EntityState.Deleted && e.Entity.CategoriaId == categoriaId)
            .Select(e => e.Entity);

        foreach (NotaCategoria vinculo in daColuna)
        {
            if (posicoes.TryGetValue(vinculo.NotaId, out int posicao))
            {
                vinculo.Posicao = posicao;
            }
        }
    }
}
