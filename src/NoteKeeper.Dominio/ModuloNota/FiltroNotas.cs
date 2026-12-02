namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// Critérios de consulta da listagem de notas: arquivamento (RN08), categoria (RF10),
/// busca por texto (RF11) e ordenação (RF12).
/// </summary>
/// <remarks>
/// As expressões usadas em <see cref="Aplicar"/> são traduzíveis pelo EF Core para SQL
/// e também funcionam em coleções em memória, então a mesma regra vale no banco e nos testes.
/// </remarks>
public sealed record FiltroNotas
{
    /// <summary>
    /// <c>false</c> lista só as notas ativas (padrão); <c>true</c> lista só as arquivadas.
    /// </summary>
    public bool Arquivadas { get; init; }

    /// <summary>
    /// Categoria que a nota deve ter. Ignorada quando <see cref="SemCategoria"/> é <c>true</c>.
    /// </summary>
    public Guid? CategoriaId { get; init; }

    /// <summary>
    /// Lista só as notas que não têm nenhuma categoria.
    /// </summary>
    public bool SemCategoria { get; init; }

    /// <summary>
    /// Texto procurado no título e na descrição, sem diferenciar maiúsculas/minúsculas.
    /// </summary>
    public string? Busca { get; init; }

    public OrdenacaoNotas Ordenacao { get; init; } = OrdenacaoNotas.Prioridade;

    public IQueryable<Nota> Aplicar(IQueryable<Nota> notas)
    {
        notas = notas.Where(n => n.Arquivada == Arquivadas);

        if (SemCategoria)
        {
            notas = notas.Where(n => !n.Categorias.Any());
        }
        else if (CategoriaId is Guid categoriaId)
        {
            notas = notas.Where(n => n.Categorias.Any(c => c.Id == categoriaId));
        }

        if (!string.IsNullOrWhiteSpace(Busca))
        {
            string termo = Busca.Trim().ToUpper();

            notas = notas.Where(n =>
                n.Titulo.ToUpper().Contains(termo)
                || (n.Descricao != null && n.Descricao.ToUpper().Contains(termo)));
        }

        return Ordenacao switch
        {
            OrdenacaoNotas.MaisRecentes => notas.OrderByDescending(n => n.DataCriacao),
            OrdenacaoNotas.MaisAntigas => notas.OrderBy(n => n.DataCriacao),
            // A ordem manual é por coluna e é aplicada na montagem do quadro; aqui fica a ordem de criação.
            OrdenacaoNotas.Manual => notas.OrderBy(n => n.DataCriacao),
            _ => notas.OrderByDescending(n => n.Prioridade).ThenByDescending(n => n.DataCriacao)
        };
    }
}