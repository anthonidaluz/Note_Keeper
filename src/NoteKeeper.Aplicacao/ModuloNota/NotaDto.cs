using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

public record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    bool Arquivada,
    DateTime DataCriacao,
    DateTime? DataAtualizacao,
    Cor Cor,
    IReadOnlyList<ItemChecklistDto> Itens,
    IReadOnlyList<CategoriaDaNotaDto> Categorias,
    bool Fixada = false)
{
    public static NotaDto De(Nota nota) => new(
        nota.Id,
        nota.Titulo,
        nota.Descricao,
        nota.Prioridade,
        nota.Arquivada,
        nota.DataCriacao,
        nota.DataAtualizacao,
        nota.Cor,
        nota.Itens.OrderBy(i => i.Ordem).Select(ItemChecklistDto.De).ToList(),
        nota.Categorias
            .OrderBy(c => c.Posicao)
            .ThenBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase)
            .Select(CategoriaDaNotaDto.De)
            .ToList(),
        nota.Fixada);
}

public record ItemChecklistDto(Guid Id, string Texto, bool Concluido)
{
    public static ItemChecklistDto De(ItemChecklist item) => new(item.Id, item.Texto, item.Concluido);
}

/// <summary>
/// Categoria como aparece no cartão da nota: nome e cor.
/// </summary>
public record CategoriaDaNotaDto(Guid Id, string Titulo, Cor Cor)
{
    public static CategoriaDaNotaDto De(Categoria categoria) => new(categoria.Id, categoria.Titulo, categoria.Cor);
}
