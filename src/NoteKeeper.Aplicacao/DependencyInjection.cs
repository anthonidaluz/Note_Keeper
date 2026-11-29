using Microsoft.Extensions.DependencyInjection;

namespace NoteKeeper.Aplicacao;

public static class DependencyInjection
{
    public static IServiceCollection AddCamadaAplicacao(this IServiceCollection services)
    {
        // Serviços de aplicação serão registrados aqui a partir da Fase 1.
        return services;
    }
}
