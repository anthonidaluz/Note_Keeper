using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

/// <summary>
/// Dados informados no cadastro/edição de uma nota (RF05, RF06).
/// </summary>
public record DadosNotaDto(
    string? Titulo,
    string? Descricao,
    Prioridade Prioridade,
    IReadOnlyCollection<Guid> CategoriasIds);