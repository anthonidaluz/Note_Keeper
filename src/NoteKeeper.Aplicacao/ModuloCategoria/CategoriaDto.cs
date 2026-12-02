using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

/// <param name="QuantidadeNotas">Todas as notas da categoria, inclusive arquivadas (exclusão, RF03).</param>
/// <param name="QuantidadeNotasAtivas">Só as notas ativas: os cartões da coluna no quadro.</param>
public record CategoriaDto(Guid Id, string Titulo, int QuantidadeNotas, int QuantidadeNotasAtivas = 0)
{
    public static CategoriaDto De(Categoria categoria, int quantidadeNotas, int quantidadeNotasAtivas = 0) =>
        new(categoria.Id, categoria.Titulo, quantidadeNotas, quantidadeNotasAtivas);
}