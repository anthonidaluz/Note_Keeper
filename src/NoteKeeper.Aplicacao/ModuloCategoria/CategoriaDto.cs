using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

public record CategoriaDto(Guid Id, string Titulo, int QuantidadeNotas)
{
    public static CategoriaDto De(Categoria categoria, int quantidadeNotas) =>
        new(categoria.Id, categoria.Titulo, quantidadeNotas);
}