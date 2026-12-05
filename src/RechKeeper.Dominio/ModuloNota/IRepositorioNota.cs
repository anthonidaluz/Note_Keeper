using RechKeeper.Dominio.Compartilhado;

namespace RechKeeper.Dominio.ModuloNota;

/// <summary>
/// Repositório de notas, com a consulta filtrada da listagem.
/// </summary>
public interface IRepositorioNota : IRepositorio<Nota>
{
    /// <summary>
    /// Seleciona as notas que atendem ao filtro, já ordenadas.
    /// </summary>
    Task<List<Nota>> SelecionarAsync(FiltroNotas filtro);
}