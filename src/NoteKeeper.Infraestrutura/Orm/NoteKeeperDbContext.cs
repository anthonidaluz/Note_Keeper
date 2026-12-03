using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Infraestrutura.Orm;

public class NoteKeeperDbContext(DbContextOptions<NoteKeeperDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Nota> Notas => Set<Nota>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(NoteKeeperDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }

    public async Task CommitAsync()
    {
        await SaveChangesAsync();
    }

    public Task RollbackAsync()
    {
        ChangeTracker.Clear();

        return Task.CompletedTask;
    }
}
