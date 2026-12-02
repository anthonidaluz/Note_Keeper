namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// Vínculo entre uma nota e uma categoria, com a ordem da nota na coluna dessa categoria.
/// </summary>
/// <remarks>
/// O vínculo nasce com o instante atual (em ticks), o que põe a nota no fim da coluna sem consultar o banco;
/// reordenar a coluna regrava 0..n-1, sempre menores que qualquer valor em ticks.
/// </remarks>
public class NotaCategoria
{
    public Guid NotaId { get; set; }

    public Guid CategoriaId { get; set; }

    public long Posicao { get; set; } = DateTime.UtcNow.Ticks;
}
