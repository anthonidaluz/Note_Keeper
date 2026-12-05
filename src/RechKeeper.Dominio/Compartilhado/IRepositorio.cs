namespace RechKeeper.Dominio.Compartilhado;

public interface IRepositorio<T> where T : EntidadeBase
{
    void Cadastrar(T registro);

    void Editar(T registro);

    void Excluir(T registro);

    Task<T?> SelecionarPorIdAsync(Guid id);

    Task<List<T>> SelecionarTodosAsync();
}
