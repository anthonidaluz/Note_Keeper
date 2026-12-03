using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

/// <summary>
/// Categoria como aparece no mural de categorias (RF04): nome, cor e quantidade de notas ativas.
/// </summary>
public record CategoriaDto(Guid Id, string Titulo, Cor Cor, int QuantidadeNotas)
{
    public static CategoriaDto De(Categoria categoria, int quantidadeNotas) =>
        new(categoria.Id, categoria.Titulo, categoria.Cor, quantidadeNotas);
}

/// <summary>
/// Dados informados no cadastro/edição de uma categoria (RF01, RF02).
/// </summary>
public record DadosCategoriaDto(string? Titulo, Cor Cor = Cor.Padrao);
