using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

/// <summary>
/// Dados informados no cadastro/edição de uma nota (RF05, RF06), com a cor (RF15) e a lista (RF16).
/// </summary>
public record DadosNotaDto(
    string? Titulo,
    string? Descricao,
    Prioridade Prioridade,
    Cor Cor = Cor.Padrao,
    IReadOnlyList<DadosItemChecklist>? Itens = null);