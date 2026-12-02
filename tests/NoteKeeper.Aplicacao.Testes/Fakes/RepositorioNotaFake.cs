using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.Testes.Fakes;

internal sealed class RepositorioNotaFake : IRepositorioNota
{
    public List<Nota> Registros { get; } = [];

    public void Cadastrar(Nota registro) => Registros.Add(registro);

    public void Editar(Nota registro) { }

    public void Excluir(Nota registro) => Registros.Remove(registro);

    public Task<Nota?> SelecionarPorIdAsync(Guid id)
    {
        return Task.FromResult(Registros.FirstOrDefault(n => n.Id == id));
    }

    public Task<List<Nota>> SelecionarTodosAsync()
    {
        return Task.FromResult(Registros.ToList());
    }

    /// <summary>
    /// Usa o mesmo <see cref="FiltroNotas.Aplicar"/> do repositório real, sobre a lista em memória.
    /// </summary>
    public Task<List<Nota>> SelecionarAsync(FiltroNotas filtro)
    {
        return Task.FromResult(filtro.Aplicar(Registros.AsQueryable()).ToList());
    }

    /// <summary>
    /// Posições das notas nas colunas de categoria, como na tabela NotaCategoria.
    /// </summary>
    public Dictionary<(Guid NotaId, Guid CategoriaId), long> Posicoes { get; } = [];

    public Task<List<NotaCategoria>> SelecionarPosicoesAsync(IEnumerable<Guid> notasIds)
    {
        HashSet<Guid> ids = notasIds.ToHashSet();

        List<NotaCategoria> vinculos = Posicoes
            .Where(p => ids.Contains(p.Key.NotaId))
            .Select(p => new NotaCategoria { NotaId = p.Key.NotaId, CategoriaId = p.Key.CategoriaId, Posicao = p.Value })
            .ToList();

        return Task.FromResult(vinculos);
    }

    public Task DefinirOrdemAsync(Guid? categoriaId, IReadOnlyList<Guid> notasIds)
    {
        List<Guid> ids = notasIds.Distinct().ToList();

        for (int i = 0; i < ids.Count; i++)
        {
            Nota? nota = Registros.FirstOrDefault(n => n.Id == ids[i]);

            if (nota is null)
            {
                continue;
            }

            if (categoriaId is Guid id)
            {
                if (nota.Categorias.Any(c => c.Id == id))
                {
                    Posicoes[(nota.Id, id)] = i;
                }
            }
            else
            {
                nota.DefinirPosicaoSemCategoria(i);
            }
        }

        return Task.CompletedTask;
    }
}