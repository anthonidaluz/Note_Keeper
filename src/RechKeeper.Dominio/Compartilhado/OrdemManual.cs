namespace RechKeeper.Dominio.Compartilhado;

/// <summary>
/// Ordem feita à mão, arrastando os cartões (RF18). O mural pode mostrar só parte dos registros (um
/// filtro, a seção "Fixadas"): os registros mostrados trocam de lugar só entre as posições que já
/// ocupavam, e os outros ficam onde estavam.
/// </summary>
public static class OrdemManual
{
    /// <param name="atuais">Todos os registros, na ordem manual de hoje.</param>
    /// <param name="idsNaNovaOrdem">Os registros arrastados, na ordem nova. Ids desconhecidos ou repetidos são ignorados.</param>
    /// <returns>Todos os registros, na ordem nova.</returns>
    public static List<T> Reordenar<T>(IReadOnlyList<T> atuais, IEnumerable<Guid> idsNaNovaOrdem) where T : EntidadeBase
    {
        Dictionary<Guid, T> porId = atuais.ToDictionary(r => r.Id);

        Queue<T> movidos = new(idsNaNovaOrdem
            .Distinct()
            .Where(porId.ContainsKey)
            .Select(id => porId[id]));

        HashSet<Guid> idsMovidos = movidos.Select(r => r.Id).ToHashSet();

        return atuais.Select(r => idsMovidos.Contains(r.Id) ? movidos.Dequeue() : r).ToList();
    }
}
