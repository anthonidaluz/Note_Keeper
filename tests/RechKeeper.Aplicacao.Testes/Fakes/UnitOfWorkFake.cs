using RechKeeper.Dominio.Compartilhado;

namespace RechKeeper.Aplicacao.Testes.Fakes;

internal sealed class UnitOfWorkFake : IUnitOfWork
{
    public int Commits { get; private set; }

    public int Rollbacks { get; private set; }

    public Task CommitAsync()
    {
        Commits++;

        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        Rollbacks++;

        return Task.CompletedTask;
    }
}