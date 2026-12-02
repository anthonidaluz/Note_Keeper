namespace NoteKeeper.Aplicacao.ModuloNota;

/// <summary>
/// Uma coluna do quadro: uma categoria ou, com <see cref="CategoriaId"/> <c>null</c>, "Sem categoria".
/// </summary>
public record ColunaDto(Guid? CategoriaId, string Titulo, List<NotaDto> Notas)
{
    public bool SemCategoria => CategoriaId is null;
}

/// <summary>
/// Quadro de notas ativas em colunas (RF14). <see cref="OrdemManual"/> indica se as notas estão na ordem
/// definida pelo usuário — só nela faz sentido reordenar arrastando dentro da coluna.
/// </summary>
public record QuadroDto(List<ColunaDto> Colunas, bool OrdemManual);
