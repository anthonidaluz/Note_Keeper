using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.Infraestrutura.ModuloCategoria;
using NoteKeeper.Infraestrutura.ModuloNota;
using NoteKeeper.Infraestrutura.Orm;

namespace NoteKeeper.Infraestrutura;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaInfraestrutura(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("A connection string 'SqlServer' não foi configurada.");

        services.AddDbContext<NoteKeeperDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<NoteKeeperDbContext>());

        services.AddScoped<IRepositorioCategoria, RepositorioCategoriaEmOrm>();
        services.AddScoped<IRepositorioNota, RepositorioNotaEmOrm>();

        return services;
    }
}
