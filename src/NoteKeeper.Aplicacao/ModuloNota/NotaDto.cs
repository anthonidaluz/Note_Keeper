using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

public record CategoriaDaNotaDto(Guid Id, string Titulo);

public record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    bool Arquivada,
    DateTime DataCriacao,
    DateTime? DataAtualizacao,
    List<CategoriaDaNotaDto> Categorias)
{
    public static NotaDto De(Nota nota) => new(
        nota.Id,
        nota.Titulo,
        nota.Descricao,
        nota.Prioridade,
        nota.Arquivada,
        nota.DataCriacao,
        nota.DataAtualizacao,
        nota.Categorias
            .OrderBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase)
            .Select(c => new CategoriaDaNotaDto(c.Id, c.Titulo))
            .ToList());
}