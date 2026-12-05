using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.WebApp.Extensions;

/// <summary>
/// Nome e classe CSS das cores de cartão (RF15). As cores em si ficam em <c>site.css</c>.
/// </summary>
public static class CorExtensions
{
    public static string Nome(this Cor cor) => cor switch
    {
        Cor.Padrao => "Padrão",
        Cor.Vermelho => "Vermelho",
        Cor.Laranja => "Laranja",
        Cor.Amarelo => "Amarelo",
        Cor.Verde => "Verde",
        Cor.Turquesa => "Turquesa",
        Cor.Azul => "Azul",
        Cor.AzulEscuro => "Azul-escuro",
        Cor.Roxo => "Roxo",
        Cor.Rosa => "Rosa",
        Cor.Marrom => "Marrom",
        Cor.Cinza => "Cinza",
        _ => cor.ToString()
    };

    /// <summary>
    /// Classe que define <c>--cor-nota</c>; vazia na cor padrão (o cartão usa a superfície do tema).
    /// </summary>
    public static string Classe(this Cor cor) => cor == Cor.Padrao || !Enum.IsDefined(cor)
        ? string.Empty
        : $"com-cor cor-{cor.ToString().ToLowerInvariant()}";

    public static IEnumerable<Cor> Opcoes() => Enum.GetValues<Cor>();
}
