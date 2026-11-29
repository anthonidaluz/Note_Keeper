using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

public record CategoriaDto(Guid Id, string Titulo)
{
    public static CategoriaDto De(Categoria categoria) => new(categoria.Id, categoria.Titulo);
}