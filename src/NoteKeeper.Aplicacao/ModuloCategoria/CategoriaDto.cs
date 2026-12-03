using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

/// <summary>
/// Categoria como aparece no mural de categorias (RF04): nome, cor, quantidade de notas ativas e as
/// notas ativas mais recentes, para a prévia do cartão.
/// </summary>
public record CategoriaDto(Guid Id, string Titulo, Cor Cor, int QuantidadeNotas, IReadOnlyList<ResumoNota> NotasRecentes)
{
    public static CategoriaDto De(Categoria categoria, int quantidadeNotas, IReadOnlyList<ResumoNota>? notasRecentes = null) =>
        new(categoria.Id, categoria.Titulo, categoria.Cor, quantidadeNotas, notasRecentes ?? []);
}

/// <summary>
/// Dados informados no cadastro/edição de uma categoria (RF01, RF02).
/// </summary>
public record DadosCategoriaDto(string? Titulo, Cor Cor = Cor.Padrao);
