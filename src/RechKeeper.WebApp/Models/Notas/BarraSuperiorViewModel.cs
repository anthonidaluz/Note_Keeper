namespace RechKeeper.WebApp.Models.Notas;

/// <summary>Página em que a pessoa está, para destacar a seção no header.</summary>
public enum SecaoAtual
{
    Nenhuma,
    Notas,
    Arquivadas,
    Categorias,
    NotaAberta
}

public static class Secoes
{
    public static SecaoAtual Para(string? controlador, string? acao) => (controlador, acao) switch
    {
        ("Notas", "Arquivadas") => SecaoAtual.Arquivadas,
        ("Notas", "Index") => SecaoAtual.Notas,
        ("Notas", _) => SecaoAtual.NotaAberta,
        ("Categorias", _) => SecaoAtual.Categorias,
        _ => SecaoAtual.Nenhuma
    };
}

/// <summary>
/// Linha do header: a marca e as seções Notas, Arquivadas e Categorias.
/// </summary>
public sealed class BarraSuperiorViewModel
{
    public SecaoAtual Secao { get; init; }

    public static BarraSuperiorViewModel Para(string? controlador, string? acao) =>
        new() { Secao = Secoes.Para(controlador, acao) };
}
