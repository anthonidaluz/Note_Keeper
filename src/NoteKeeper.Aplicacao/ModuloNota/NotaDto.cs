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
    IReadOnlyList<ItemChecklistDto> Itens)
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
        nota.Itens.OrderBy(i => i.Ordem).Select(ItemChecklistDto.De).ToList());
}

public record ItemChecklistDto(Guid Id, string Texto, bool Concluido)
{
    public static ItemChecklistDto De(ItemChecklist item) => new(item.Id, item.Texto, item.Concluido);
}