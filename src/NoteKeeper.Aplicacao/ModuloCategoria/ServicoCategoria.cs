using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

public class ServicoCategoria(IRepositorioCategoria repositorioCategoria, IUnitOfWork unitOfWork)
{
    public const string MensagemNaoEncontrada = "Categoria não encontrada.";
    public const string MensagemTituloDuplicado = "Já existe uma categoria com este título.";

    public async Task<Resultado<Guid>> CadastrarAsync(string? titulo)
    {
        Categoria categoria = new(titulo);

        List<string> erros = await ValidarAsync(categoria);

        if (erros.Count > 0)
        {
            return Resultado.Falha<Guid>(erros);
        }

        repositorioCategoria.Cadastrar(categoria);

        await unitOfWork.CommitAsync();

        return Resultado.Ok(categoria.Id);
    }

    public async Task<Resultado> EditarAsync(Guid id, string? titulo)
    {
        Categoria? categoria = await repositorioCategoria.SelecionarPorIdAsync(id);

        if (categoria is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        categoria.Atualizar(titulo);

        List<string> erros = await ValidarAsync(categoria);

        if (erros.Count > 0)
        {
            await unitOfWork.RollbackAsync();

            return Resultado.Falha(erros);
        }

        repositorioCategoria.Editar(categoria);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    public async Task<Resultado> ExcluirAsync(Guid id)
    {
        Categoria? categoria = await repositorioCategoria.SelecionarPorIdAsync(id);

        if (categoria is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        repositorioCategoria.Excluir(categoria);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    public async Task<Resultado<CategoriaDto>> SelecionarPorIdAsync(Guid id)
    {
        Categoria? categoria = await repositorioCategoria.SelecionarPorIdAsync(id);

        if (categoria is null)
        {
            return Resultado.Falha<CategoriaDto>(MensagemNaoEncontrada);
        }

        Dictionary<Guid, int> quantidades = await repositorioCategoria.ContarNotasPorCategoriaAsync();

        return Resultado.Ok(CategoriaDto.De(categoria, quantidades.GetValueOrDefault(categoria.Id)));
    }

    public async Task<Resultado<List<CategoriaDto>>> SelecionarTodosAsync()
    {
        List<Categoria> categorias = await repositorioCategoria.SelecionarTodosAsync();

        Dictionary<Guid, int> quantidades = await repositorioCategoria.ContarNotasPorCategoriaAsync();
        Dictionary<Guid, int> ativas = await repositorioCategoria.ContarNotasPorCategoriaAsync(somenteAtivas: true);

        List<CategoriaDto> dtos = categorias
            .OrderBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase)
            .Select(c => CategoriaDto.De(c, quantidades.GetValueOrDefault(c.Id), ativas.GetValueOrDefault(c.Id)))
            .ToList();

        return Resultado.Ok(dtos);
    }

    /// <summary>
    /// O título é opcional; quando preenchido, é único sem diferenciar maiúsculas/minúsculas (RN03, RN04).
    /// </summary>
    private async Task<List<string>> ValidarAsync(Categoria categoria)
    {
        List<string> erros = categoria.Validar();

        if (erros.Count == 0 && categoria.PossuiTitulo
            && await repositorioCategoria.ExisteComTituloAsync(categoria.Titulo, categoria.Id))
        {
            erros.Add(MensagemTituloDuplicado);
        }

        return erros;
    }
}