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

    public const string MensagemItemNaoEncontrado = "Item da lista não encontrado.";

    public const string MensagemFixarArquivada = "Notas arquivadas não podem ser fixadas.";

    public async Task<Resultado<Guid>> CadastrarAsync(DadosNotaDto dados)
    {
        List<Categoria> categorias = await SelecionarCategoriasAsync(dados.CategoriaIds) ?? [];

        Nota nota = new(dados.Titulo, dados.Descricao, dados.Prioridade, dados.Cor, dados.Itens, categorias);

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

        List<Categoria>? categorias = await SelecionarCategoriasAsync(dados.CategoriaIds);

        nota.Atualizar(dados.Titulo, dados.Descricao, dados.Prioridade, dados.Cor, dados.Itens, categorias);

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
    public Task<Resultado> ArquivarAsync(Guid id) => AlterarAsync(id, nota =>
    {
        nota.Arquivar();
        return null;
    });

    /// <summary>
    /// Desarquiva a nota (RF13). Desarquivar uma nota ativa não altera nada.
    /// </summary>
    public Task<Resultado> DesarquivarAsync(Guid id) => AlterarAsync(id, nota =>
    {
        nota.Desarquivar();
        return null;
    });

    /// <summary>
    /// Fixa a nota no topo do mural (RF17). Notas arquivadas não podem ser fixadas.
    /// </summary>
    public Task<Resultado> FixarAsync(Guid id) =>
        AlterarAsync(id, nota => nota.DefinirFixacao(true) ? null : MensagemFixarArquivada);

    /// <summary>
    /// Tira a nota do topo do mural (RF17).
    /// </summary>
    public Task<Resultado> DesafixarAsync(Guid id) => AlterarAsync(id, nota =>
    {
        nota.DefinirFixacao(false);
        return null;
    });

    /// <summary>
    /// Salva a ordem personalizada depois de arrastar os cartões (RF18). <paramref name="ids"/> são as
    /// notas do mural arrastado, na ordem nova; as demais notas mantêm o lugar (<see cref="OrdemManual"/>).
    /// </summary>
    public async Task<Resultado> ReordenarAsync(IReadOnlyList<Guid> ids)
    {
        List<Nota> atuais = (await repositorioNota.SelecionarTodosAsync())
            .OrderBy(n => n.Posicao)
            .ThenByDescending(n => n.DataCriacao)
            .ToList();

        List<Nota> reordenadas = OrdemManual.Reordenar(atuais, ids);

        for (int i = 0; i < reordenadas.Count; i++)
        {
            if (reordenadas[i].Posicao != i)
            {
                reordenadas[i].DefinirPosicao(i);
                repositorioNota.Editar(reordenadas[i]);
            }
        }

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Troca a cor do cartão da nota (RF15).
    /// </summary>
    public Task<Resultado> DefinirCorAsync(Guid id, Cor cor) => AlterarAsync(id, nota =>
    {
        nota.DefinirCor(cor);
        return null;
    });

    /// <summary>
    /// Marca ou desmarca um item da lista de tarefas da nota (RF16).
    /// </summary>
    public Task<Resultado> AlternarItemAsync(Guid id, Guid itemId) =>
        AlterarAsync(id, nota => nota.AlternarItem(itemId) ? null : MensagemItemNaoEncontrado);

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

    /// <summary>
    /// Categorias escolhidas para a nota; ids que não existem (ex.: categoria excluída em outra aba)
    /// são ignorados. Sem ids informados, devolve <c>null</c>.
    /// </summary>
    private async Task<List<Categoria>?> SelecionarCategoriasAsync(IReadOnlyList<Guid>? ids)
    {
        if (ids is null)
        {
            return null;
        }

        return ids.Count == 0 ? [] : await repositorioCategoria.SelecionarPorIdsAsync(ids);
    }

    /// <summary>
    /// Aplica uma alteração pontual na nota. A alteração devolve uma mensagem de erro, ou <c>null</c>
    /// se deu certo; depois dela a nota ainda precisa ser válida.
    /// </summary>
    private async Task<Resultado> AlterarAsync(Guid id, Func<Nota, string?> alteracao)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(id);

        if (nota is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        List<string> erros = alteracao(nota) is string erro ? [erro] : nota.Validar();

        if (erros.Count > 0)
        {
            await unitOfWork.RollbackAsync();

            return Resultado.Falha(erros);
        }

        repositorioNota.Editar(nota);

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }
}