namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// Item da lista de tarefas de uma nota (RF16). Só existe dentro da nota, que controla a sua ordem.
/// </summary>
public class ItemChecklist
{
    public const int TamanhoMaximoTexto = 200;

    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Texto { get; private set; } = string.Empty;

    public bool Concluido { get; private set; }

    public int Ordem { get; private set; }

    protected ItemChecklist() { }

    internal ItemChecklist(string texto, bool concluido, int ordem)
    {
        Atualizar(texto, concluido, ordem);
    }

    internal void Atualizar(string texto, bool concluido, int ordem)
    {
        Texto = texto;
        Concluido = concluido;
        Ordem = ordem;
    }

    internal void Alternar()
    {
        Concluido = !Concluido;
    }
}
