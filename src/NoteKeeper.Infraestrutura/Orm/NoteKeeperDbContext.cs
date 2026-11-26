using Microsoft.EntityFrameworkCore;
using NoteKeeper.Dominio.Compartilhado;

namespace NoteKeeper.Infraestrutura.Orm;

public class NoteKeeperDbContext(DbContextOptions<NoteKeeperDbContext> options)
    : DbContext(options), IUnitOfWork
{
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
