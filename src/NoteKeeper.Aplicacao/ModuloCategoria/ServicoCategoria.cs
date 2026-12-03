using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloCategoria;

public class ServicoCategoria(IRepositorioCategoria repositorioCategoria, IUnitOfWork unitOfWork)
{
    public const string MensagemNaoEncontrada = "Categoria não encontrada.";

    public const string MensagemTituloDuplicado = "Já existe uma categoria com este nome.";

    /// <summary>
    /// Quantas notas recentes aparecem no cartão da categoria.
    /// </summary>
    public const int QuantidadeNotasRecentes = 3;

    public async Task<Resultado<Guid>> CadastrarAsync(DadosCategoriaDto dados)
    {
        Categoria categoria = new(dados.Titulo, dados.Cor);

        List<string> erros = await ValidarAsync(categoria);

        if (erros.Count > 0)
        {
            return Resultado.Falha<Guid>(erros);
        }

        // Categorias novas entram no fim da ordem manual (RF18).
        List<Categoria> existentes = await repositorioCategoria.SelecionarTodosAsync();
        categoria.DefinirPosicao(existentes.Count == 0 ? 0 : existentes.Max(c => c.Posicao) + 1);

        repositorioCategoria.Cadastrar(categoria);

        await unitOfWork.CommitAsync();

        return Resultado.Ok(categoria.Id);
    }

    public async Task<Resultado> EditarAsync(Guid id, DadosCategoriaDto dados)
    {
        Categoria? categoria = await repositorioCategoria.SelecionarPorIdAsync(id);

        if (categoria is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        categoria.Atualizar(dados.Titulo, dados.Cor);

        return await SalvarAsync(categoria);
    }

    /// <summary>
    /// Troca a cor do cartão da categoria, pelo ícone de paleta do próprio cartão.
    /// </summary>
    public async Task<Resultado> DefinirCorAsync(Guid id, Cor cor)
    {
        Categoria? categoria = await repositorioCategoria.SelecionarPorIdAsync(id);

        if (categoria is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        categoria.DefinirCor(cor);

        return await SalvarAsync(categoria);
    }

    /// <summary>
    /// Exclui a categoria; as notas continuam, só perdem o vínculo (RN07).
    /// </summary>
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

        Dictionary<Guid, int> quantidades = await repositorioCategoria.ContarNotasAtivasPorCategoriaAsync();

        return Resultado.Ok(CategoriaDto.De(categoria, quantidades.GetValueOrDefault(categoria.Id)));
    }

    /// <summary>
    /// Salva a ordem das categorias depois de arrastar os cartões (RF18). Ids desconhecidos são ignorados;
    /// categorias que não vieram mantêm o lugar.
    /// </summary>
    public async Task<Resultado> ReordenarAsync(IReadOnlyList<Guid> ids)
    {
        List<Categoria> atuais = (await repositorioCategoria.SelecionarTodosAsync())
            .OrderBy(c => c.Posicao)
            .ThenBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        List<Categoria> reordenadas = OrdemManual.Reordenar(atuais, ids);

        for (int i = 0; i < reordenadas.Count; i++)
        {
            if (reordenadas[i].Posicao != i)
            {
                reordenadas[i].DefinirPosicao(i);
                repositorioCategoria.Editar(reordenadas[i]);
            }
        }

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Lista as categorias na ordem arrastada pelo usuário (no empate, pelo nome), com a quantidade de
    /// notas ativas de cada uma e as mais recentes (RF04, RF18).
    /// </summary>
    public async Task<Resultado<List<CategoriaDto>>> SelecionarTodosAsync()
    {
        List<Categoria> categorias = await repositorioCategoria.SelecionarTodosAsync();

        Dictionary<Guid, int> quantidades = await repositorioCategoria.ContarNotasAtivasPorCategoriaAsync();

        Dictionary<Guid, List<ResumoNota>> recentes =
            await repositorioCategoria.SelecionarNotasRecentesPorCategoriaAsync(QuantidadeNotasRecentes);

        List<CategoriaDto> dtos = categorias
            .OrderBy(c => c.Posicao)
            .ThenBy(c => c.Titulo, StringComparer.CurrentCultureIgnoreCase)
            .Select(c => CategoriaDto.De(c, quantidades.GetValueOrDefault(c.Id), recentes.GetValueOrDefault(c.Id)))
            .ToList();

        return Resultado.Ok(dtos);
    }

    private async Task<Resultado> SalvarAsync(Categoria categoria)
    {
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

    /// <summary>
    /// Regras da categoria (RN03) e nome único, sem diferenciar maiúsculas/minúsculas (RN04).
    /// </summary>
    private async Task<List<string>> ValidarAsync(Categoria categoria)
    {
        List<string> erros = categoria.Validar();

        if (erros.Count == 0 && await repositorioCategoria.ExisteComTituloAsync(categoria.Titulo, categoria.Id))
        {
            erros.Add(MensagemTituloDuplicado);
        }

        return erros;
    }
}
