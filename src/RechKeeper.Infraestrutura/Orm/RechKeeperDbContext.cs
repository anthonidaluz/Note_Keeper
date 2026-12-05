using Microsoft.EntityFrameworkCore;
using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Dominio.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.Infraestrutura.Orm;

public class RechKeeperDbContext(DbContextOptions<RechKeeperDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<Nota> Notas => Set<Nota>();

    public DbSet<Categoria> Categorias => Set<Categoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RechKeeperDbContext).Assembly);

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
