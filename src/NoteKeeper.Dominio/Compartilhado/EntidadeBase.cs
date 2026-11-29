namespace NoteKeeper.Dominio.Compartilhado;

public abstract class EntidadeBase
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public abstract List<string> Validar();
}
