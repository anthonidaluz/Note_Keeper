using RechKeeper.Dominio.Compartilhado;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.Dominio.ModuloCategoria;

/// <summary>
/// Categoria para agrupar notas (RF01–RF04), com nome e cor do cartão. Uma nota pode ter várias.
/// </summary>
public class Categoria : EntidadeBase
{
    public const int TamanhoMinimoTitulo = 2;
    public const int TamanhoMaximoTitulo = 50;

    public string Titulo { get; private set; } = string.Empty;

    public Cor Cor { get; private set; }

    public DateTime DataCriacao { get; private set; }

    /// <summary>
    /// Lugar da categoria na ordem arrastada pelo usuário (RF18): menor vem antes; no empate, o nome.
    /// </summary>
    public int Posicao { get; private set; }

    /// <summary>
    /// Notas vinculadas (navegação do EF Core; o vínculo é definido pela nota).
    /// </summary>
    public List<Nota> Notas { get; private set; } = [];

    protected Categoria() { }

    public Categoria(string? titulo, Cor cor = Cor.Padrao)
    {
        DefinirDados(titulo, cor);

        DataCriacao = DateTime.Now;
    }

    /// <summary>
    /// Define o lugar da categoria na ordem manual (RF18).
    /// </summary>
    public void DefinirPosicao(int posicao) => Posicao = posicao;

    public void Atualizar(string? titulo, Cor cor)
    {
        DefinirDados(titulo, cor);
    }

    /// <summary>
    /// Troca a cor do cartão da categoria.
    /// </summary>
    public void DefinirCor(Cor cor)
    {
        Cor = cor;
    }

    /// <summary>
    /// Título obrigatório, de 2 a 50 caracteres (RN03), e cor válida.
    /// </summary>
    public override List<string> Validar()
    {
        List<string> erros = [];

        if (Titulo.Length == 0)
        {
            erros.Add("O nome da categoria é obrigatório.");
        }
        else if (Titulo.Length is < TamanhoMinimoTitulo or > TamanhoMaximoTitulo)
        {
            erros.Add($"O nome da categoria deve ter entre {TamanhoMinimoTitulo} e {TamanhoMaximoTitulo} caracteres.");
        }

        if (!Enum.IsDefined(Cor))
        {
            erros.Add("A cor informada é inválida.");
        }

        return erros;
    }

    private void DefinirDados(string? titulo, Cor cor)
    {
        Titulo = titulo?.Trim() ?? string.Empty;
        Cor = cor;
    }
}
