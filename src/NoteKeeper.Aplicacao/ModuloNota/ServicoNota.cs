using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Aplicacao.ModuloNota;

public class ServicoNota(
    IRepositorioNota repositorioNota,
    IRepositorioCategoria repositorioCategoria,
    IUnitOfWork unitOfWork)
{
    public const string MensagemNaoEncontrada = "Nota não encontrada.";
    public const string MensagemCategoriaInexistente = "Uma ou mais categorias selecionadas não existem mais.";

    public async Task<Resultado<Guid>> CadastrarAsync(DadosNotaDto dados)
    {
        List<Categoria>? categorias = await SelecionarCategoriasAsync(dados.CategoriasIds);

        if (categorias is null)
        {
            return Resultado.Falha<Guid>(MensagemCategoriaInexistente);
        }

        Nota nota = new(dados.Titulo, dados.Descricao, dados.Prioridade, categorias);

        List<string> erros = nota.Validar();

        if (erros.Count > 0)
        {
            return Resultado.Falha<Guid>(erros);
        }

        repositorioNota.Cadastrar(nota);

        await unitOfWork.CommitAsync();

        return Resultado.Ok(nota.Id);
    }

    public async Task<Resultado> EditarAsync(Guid id, DadosNotaDto dados)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(id);

        if (nota is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        List<Categoria>? categorias = await SelecionarCategoriasAsync(dados.CategoriasIds);

        if (categorias is null)
        {
            return Resultado.Falha(MensagemCategoriaInexistente);
        }

        nota.Atualizar(dados.Titulo, dados.Descricao, dados.Prioridade, categorias);

        List<string> erros = nota.Validar();

        if (erros.Count > 0)
        {
            await unitOfWork.RollbackAsync();

            return Resultado.Falha(erros);
        }

        repositorioNota.Editar(nota);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    public async Task<Resultado> ExcluirAsync(Guid id)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(id);

        if (nota is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        repositorioNota.Excluir(nota);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Arquiva a nota (RF13). Arquivar uma nota já arquivada não altera nada.
    /// </summary>
    public Task<Resultado> ArquivarAsync(Guid id) => AlterarArquivamentoAsync(id, nota => nota.Arquivar());

    /// <summary>
    /// Desarquiva a nota (RF13). Desarquivar uma nota ativa não altera nada.
    /// </summary>
    public Task<Resultado> DesarquivarAsync(Guid id) => AlterarArquivamentoAsync(id, nota => nota.Desarquivar());

    public async Task<Resultado<NotaDto>> SelecionarPorIdAsync(Guid id)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(id);

        if (nota is null)
        {
            return Resultado.Falha<NotaDto>(MensagemNaoEncontrada);
        }

        return Resultado.Ok(NotaDto.De(nota));
    }

    /// <summary>
    /// Lista as notas que atendem ao filtro (RF09–RF12). Sem filtro, traz as notas ativas
    /// da prioridade mais alta para a mais baixa e, no empate, da mais recente para a mais antiga.
    /// </summary>
    public async Task<Resultado<List<NotaDto>>> SelecionarAsync(FiltroNotas? filtro = null)
    {
        List<Nota> notas = await repositorioNota.SelecionarAsync(filtro ?? new FiltroNotas());

        return Resultado.Ok(notas.Select(NotaDto.De).ToList());
    }

    private async Task<Resultado> AlterarArquivamentoAsync(Guid id, Action<Nota> alteracao)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(id);

        if (nota is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        alteracao(nota);

        repositorioNota.Editar(nota);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Retorna as categorias selecionadas ou <c>null</c> se alguma não existir (RN10).
    /// </summary>
    private async Task<List<Categoria>?> SelecionarCategoriasAsync(IReadOnlyCollection<Guid> ids)
    {
        List<Guid> idsDistintos = ids.Distinct().ToList();

        if (idsDistintos.Count == 0)
        {
            return [];
        }

        List<Categoria> categorias = await repositorioCategoria.SelecionarPorIdsAsync(idsDistintos);

        return categorias.Count == idsDistintos.Count ? categorias : null;
    }
}