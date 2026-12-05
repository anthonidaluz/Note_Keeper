using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Dominio.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;
using RechKeeper.Infraestrutura.ModuloCategoria;
using RechKeeper.Infraestrutura.ModuloNota;
using RechKeeper.Infraestrutura.Orm;

namespace RechKeeper.Infraestrutura;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaInfraestrutura(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("A connection string 'SqlServer' não foi configurada.");

        services.AddDbContext<RechKeeperDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<RechKeeperDbContext>());

        services.AddScoped<IRepositorioNota, RepositorioNotaEmOrm>();
        services.AddScoped<IRepositorioCategoria, RepositorioCategoriaEmOrm>();

        return services;
    }
}
