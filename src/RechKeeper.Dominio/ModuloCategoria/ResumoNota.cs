namespace RechKeeper.Dominio.ModuloCategoria;

/// <summary>
/// O mínimo de uma nota para mostrá-la no cartão da categoria: o título e, para notas sem título,
/// o início da descrição ou o primeiro item da lista.
/// </summary>
public sealed record ResumoNota(Guid Id, string Titulo, string? Descricao, string? PrimeiroItem);
