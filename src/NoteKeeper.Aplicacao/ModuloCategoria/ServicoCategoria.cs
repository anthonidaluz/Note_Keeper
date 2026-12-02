using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

public class ServicoCategoria(IRepositorioCategoria repositorioCategoria, IUnitOfWork unitOfWork)
{
    public const string MensagemNaoEncontrada = "Categoria não encontrada.";
    public const string MensagemTituloDuplicado = "Já existe uma categoria com este título.";
    public const string MensagemOrdemInvalida = "A ordem das colunas está desatualizada. Atualize a página.";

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

        List<CategoriaDto> dtos = OrdenarComoNoQuadro(categorias)
            .Select(c => CategoriaDto.De(c, quantidades.GetValueOrDefault(c.Id), ativas.GetValueOrDefault(c.Id)))
            .ToList();

        return Resultado.Ok(dtos);
    }

    /// <summary>
    /// Reordena as colunas do quadro: a categoria de <paramref name="ids"/>[i] fica na posição i (RN11).
    /// A lista precisa trazer exatamente as categorias existentes, para não gravar uma ordem desatualizada.
    /// </summary>
    public async Task<Resultado> ReordenarAsync(IReadOnlyList<Guid> ids)
    {
        List<Categoria> categorias = await repositorioCategoria.SelecionarTodosAsync();

        if (ids.Count != categorias.Count || ids.Distinct().Count() != ids.Count
            || !categorias.All(c => ids.Contains(c.Id)))
        {
            return Resultado.Falha(MensagemOrdemInvalida);
        }

        foreach (Categoria categoria in categorias)
        {
            categoria.DefinirPosicao(IndiceDe(ids, categoria.Id));

            repositorioCategoria.Editar(categoria);
        }

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Ordem das colunas no quadro; no empate (dados antigos), pelo título.
    /// </summary>
    internal static IEnumerable<Categoria> OrdenarComoNoQuadro(IEnumerable<Categoria> categorias) => categorias
        .OrderBy(c => c.Posicao)
        .ThenBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase);

    private static int IndiceDe(IReadOnlyList<Guid> ids, Guid id)
    {
        for (int i = 0; i < ids.Count; i++)
        {
            if (ids[i] == id)
            {
                return i;
            }
        }

        return -1;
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