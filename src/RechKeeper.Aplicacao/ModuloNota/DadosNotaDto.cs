using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.Aplicacao.ModuloNota;

/// <summary>
/// Dados informados no cadastro/edição de uma nota (RF05, RF06), com a cor (RF15), a lista (RF16) e
/// as categorias escolhidas (RN05). Na edição, <see cref="CategoriaIds"/> nulo mantém as categorias atuais.
/// </summary>
public record DadosNotaDto(
    string? Titulo,
    string? Descricao,
    Prioridade Prioridade,
    Cor Cor = Cor.Padrao,
    IReadOnlyList<DadosItemChecklist>? Itens = null,
    IReadOnlyList<Guid>? CategoriaIds = null);
