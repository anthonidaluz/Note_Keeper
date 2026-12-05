using Microsoft.Extensions.DependencyInjection;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Aplicacao.ModuloNota;

namespace RechKeeper.Aplicacao;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaAplicacao(this IServiceCollection services)
    {
        services.AddScoped<ServicoNota>();
        services.AddScoped<ServicoCategoria>();

        return services;
    }
}
