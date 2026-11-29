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
    /// Lista as notas não arquivadas, da prioridade mais alta para a mais baixa e,
    /// no empate, da mais recente para a mais antiga (RF09, ordenação padrão do RF12).
    /// </summary>
    public async Task<Resultado<List<NotaDto>>> SelecionarTodosAsync()
    {
        List<Nota> notas = await repositorioNota.SelecionarTodosAsync();

        List<NotaDto> dtos = notas
            .Where(n => !n.Arquivada)
            .OrderByDescending(n => n.Prioridade)
            .ThenByDescending(n => n.DataCriacao)
            .Select(NotaDto.De)
            .ToList();

        return Resultado.Ok(dtos);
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