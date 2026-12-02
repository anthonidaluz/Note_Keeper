using Microsoft.Extensions.DependencyInjection;
using NoteKeeper.Aplicacao.ModuloNota;

namespace NoteKeeper.Aplicacao;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaAplicacao(this IServiceCollection services)
    {
        services.AddScoped<ServicoNota>();

        return services;
    }
}
