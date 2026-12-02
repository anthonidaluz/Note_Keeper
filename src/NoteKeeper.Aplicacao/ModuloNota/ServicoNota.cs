using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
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
    public const string MensagemNotaArquivada = "Notas arquivadas não podem ser movidas no quadro. Desarquive a nota primeiro.";
    public const string TituloSemCategoria = "Sem categoria";

    /// <summary>
    /// Move a nota entre colunas do quadro e/ou define a ordem da coluna de destino (RF15, RN11).
    /// Tudo é gravado numa única unidade de trabalho.
    /// </summary>
    public async Task<Resultado> MoverAsync(MoverNotaDto dados)
    {
        Nota? nota = await repositorioNota.SelecionarPorIdAsync(dados.NotaId);

        if (nota is null)
        {
            return Resultado.Falha(MensagemNaoEncontrada);
        }

        if (nota.Arquivada)
        {
            return Resultado.Falha(MensagemNotaArquivada);
        }

        List<Guid> idsCategorias = new[] { dados.OrigemCategoriaId, dados.DestinoCategoriaId }
            .OfType<Guid>()
            .ToList();

        List<Categoria>? categorias = await SelecionarCategoriasAsync(idsCategorias);

        if (categorias is null)
        {
            return Resultado.Falha(MensagemCategoriaInexistente);
        }

        Categoria? origem = categorias.FirstOrDefault(c => c.Id == dados.OrigemCategoriaId);
        Categoria? destino = categorias.FirstOrDefault(c => c.Id == dados.DestinoCategoriaId);

        List<string> erros = nota.MoverEntreCategorias(origem, destino);

        if (erros.Count > 0)
        {
            await unitOfWork.RollbackAsync();

            return Resultado.Falha(erros);
        }

        repositorioNota.Editar(nota);

        if (dados.OrdemDestino is { Count: > 0 } ordem)
        {
            // A nota movida sempre faz parte da coluna de destino; se o cliente não a mandou, vai para o fim.
            List<Guid> ordemCompleta = ordem.Contains(nota.Id) ? [.. ordem] : [.. ordem, nota.Id];

            await repositorioNota.DefinirOrdemAsync(dados.DestinoCategoriaId, ordemCompleta);
        }

        await unitOfWork.CommitAsync();

        return Resultado.Ok();
    }

    /// <summary>
    /// Monta o quadro de notas (RF14): uma coluna por categoria, na ordem das colunas, e "Sem categoria" por
    /// último. Uma nota com várias categorias aparece em cada coluna dela. Com <c>?categoria=</c> só a coluna
    /// escolhida aparece. Na ordem manual, cada coluna segue as posições gravadas; nas demais, a ordem do filtro.
    /// </summary>
    public async Task<Resultado<QuadroDto>> SelecionarQuadroAsync(FiltroNotas filtro)
    {
        List<Nota> notas = await repositorioNota.SelecionarAsync(filtro);

        List<Categoria> categorias = [.. ServicoCategoria.OrdenarComoNoQuadro(await repositorioCategoria.SelecionarTodosAsync())];

        if (filtro.SemCategoria)
        {
            categorias = [];
        }
        else if (filtro.CategoriaId is Guid categoriaId)
        {
            categorias = categorias.Where(c => c.Id == categoriaId).ToList();
        }

        bool manual = filtro.Ordenacao == OrdenacaoNotas.Manual;

        Dictionary<(Guid NotaId, Guid CategoriaId), long> posicoes = manual
            ? (await repositorioNota.SelecionarPosicoesAsync(notas.Select(n => n.Id)))
                .ToDictionary(v => (v.NotaId, v.CategoriaId), v => v.Posicao)
            : [];

        List<ColunaDto> colunas = categorias
            .Select(categoria =>
            {
                IEnumerable<Nota> daColuna = notas.Where(n => n.Categorias.Any(c => c.Id == categoria.Id));

                if (manual)
                {
                    daColuna = daColuna
                        .OrderBy(n => posicoes.GetValueOrDefault((n.Id, categoria.Id), long.MaxValue))
                        .ThenBy(n => n.DataCriacao);
                }

                return new ColunaDto(categoria.Id, categoria.Titulo, daColuna.Select(NotaDto.De).ToList());
            })
            .ToList();

        if (filtro.CategoriaId is null)
        {
            IEnumerable<Nota> semCategoria = notas.Where(n => n.Categorias.Count == 0);

            if (manual)
            {
                semCategoria = semCategoria.OrderBy(n => n.PosicaoSemCategoria).ThenBy(n => n.DataCriacao);
            }

            colunas.Add(new ColunaDto(null, TituloSemCategoria, semCategoria.Select(NotaDto.De).ToList()));
        }

        return Resultado.Ok(new QuadroDto(colunas, manual));
    }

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