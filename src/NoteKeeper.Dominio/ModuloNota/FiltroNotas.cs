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
    /// Texto procurado no título, na descrição e nos itens da lista, sem diferenciar maiúsculas/minúsculas.
    /// </summary>
    public string? Busca { get; init; }

    /// <summary>
    /// Categoria que a nota deve ter (RF10). Sem ela, lista as notas de todas as categorias e as sem categoria.
    /// </summary>
    public Guid? CategoriaId { get; init; }

    public OrdenacaoNotas Ordenacao { get; init; } = OrdenacaoNotas.Prioridade;

    public IQueryable<Nota> Aplicar(IQueryable<Nota> notas)
    {
        notas = notas.Where(n => n.Arquivada == Arquivadas);

        if (CategoriaId is Guid categoriaId)
        {
            notas = notas.Where(n => n.Categorias.Any(c => c.Id == categoriaId));
        }

        if (!string.IsNullOrWhiteSpace(Busca))
        {
            string termo = Busca.Trim().ToUpper();

            notas = notas.Where(n =>
                n.Titulo.ToUpper().Contains(termo)
                || (n.Descricao != null && n.Descricao.ToUpper().Contains(termo))
                || n.Itens.Any(i => i.Texto.ToUpper().Contains(termo)));
        }

        return Ordenacao switch
        {
            OrdenacaoNotas.MaisRecentes => notas.OrderByDescending(n => n.DataCriacao),
            OrdenacaoNotas.MaisAntigas => notas.OrderBy(n => n.DataCriacao),
            OrdenacaoNotas.Personalizada => notas.OrderBy(n => n.Posicao).ThenByDescending(n => n.DataCriacao),
            _ => notas.OrderByDescending(n => n.Prioridade).ThenByDescending(n => n.DataCriacao)
        };
    }
}