namespace NoteKeeper.Aplicacao.ModuloNota;

/// <summary>
/// Movimentação de uma nota no quadro (RF15). Categoria <c>null</c> é a coluna "Sem categoria".
/// </summary>
/// <param name="OrdemDestino">
/// Ids das notas da coluna de destino na nova ordem, incluindo a nota movida. Quando <c>null</c>
/// (menu "Mover para…"), a nota vai para o fim da coluna.
/// </param>
public record MoverNotaDto(
    Guid NotaId,
    Guid? OrigemCategoriaId,
    Guid? DestinoCategoriaId,
    IReadOnlyList<Guid>? OrdemDestino = null);
