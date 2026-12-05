namespace RechKeeper.Dominio.ModuloNota;

/// <summary>
/// Item informado para a lista de tarefas da nota (RF16). <see cref="Id"/> identifica um item que
/// já existe (mantém o mesmo registro); sem ele, o item é novo. Itens sem texto são ignorados.
/// </summary>
public record DadosItemChecklist(Guid? Id, string? Texto, bool Concluido = false);
