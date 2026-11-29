namespace NoteKeeper.Aplicacao.Compartilhado;

public class Resultado
{
    public IReadOnlyList<string> Erros { get; }

    public bool Sucesso => Erros.Count == 0;

    protected Resultado(IEnumerable<string> erros)
    {
        Erros = erros.ToList();
    }

    public static Resultado Ok() => new([]);

    public static Resultado Falha(params IEnumerable<string> erros) => new(erros);

    public static Resultado<T> Ok<T>(T valor) => new(valor, []);

    public static Resultado<T> Falha<T>(params IEnumerable<string> erros) => new(default, erros);
}

public class Resultado<T> : Resultado
{
    public T? Valor { get; }

    internal Resultado(T? valor, IEnumerable<string> erros) : base(erros)
    {
        Valor = valor;
    }
}
