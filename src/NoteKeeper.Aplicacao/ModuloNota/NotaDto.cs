using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

public record NotaDto(
    Guid Id,
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    bool Arquivada,
    DateTime DataCriacao,
    DateTime? DataAtualizacao)
{
    public static NotaDto De(Nota nota) => new(
        nota.Id,
        nota.Titulo,
        nota.Descricao,
        nota.Prioridade,
        nota.Arquivada,
        nota.DataCriacao,
        nota.DataAtualizacao);
}