using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.ModuloNota;

namespace NoteKeeper.Aplicacao;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaAplicacao(this IServiceCollection services)
    {
        services.AddScoped<ServicoNota>();
        services.AddScoped<ServicoCategoria>();

        return services;
    }
}
