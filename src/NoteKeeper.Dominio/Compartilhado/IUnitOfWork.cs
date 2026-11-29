namespace NoteKeeper.Dominio.Compartilhado;

public interface IUnitOfWork
{
    Task CommitAsync();

    Task RollbackAsync();
}
