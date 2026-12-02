namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Corpo JSON de <c>POST /notas/mover</c>. Categoria <c>null</c> é a coluna "Sem categoria".
/// </summary>
public sealed class MoverNotaRequisicao
{
    public Guid NotaId { get; set; }

    public Guid? OrigemCategoriaId { get; set; }

    public Guid? DestinoCategoriaId { get; set; }

    /// <summary>
    /// Ids das notas da coluna de destino na nova ordem (inclui a nota movida).
    /// </summary>
    public List<Guid>? OrdemDestino { get; set; }
}
