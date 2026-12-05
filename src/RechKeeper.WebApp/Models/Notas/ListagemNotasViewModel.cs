using Microsoft.AspNetCore.Mvc.ModelBinding;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Aplicacao.ModuloNota;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.WebApp.Models.Notas;

/// <summary>
/// Listagem de notas com os filtros vindos da query string:
/// <c>?categoria=id&amp;busca=texto&amp;ordenacao=Prioridade|MaisRecentes|MaisAntigas</c>.
/// </summary>
public class ListagemNotasViewModel
{
    public const int TamanhoMaximoBusca = 100;

    public string? Busca { get; set; }

    /// <summary>
    /// Mostra só as notas desta categoria (RF10). Uma categoria que não existe é ignorada.
    /// </summary>
    public Guid? Categoria { get; set; }

    public OrdenacaoNotas Ordenacao { get; set; } = OrdenacaoNotas.Prioridade;

    /// <summary>
    /// Definido pela action (listagem principal ou "Arquivadas"), nunca pela query string (RN08).
    /// </summary>
    [BindNever]
    public bool Arquivadas { get; set; }

    [BindNever]
    public List<NotaDto> Notas { get; set; } = [];

    /// <summary>
    /// Todas as categorias, para escolher na caixa de criação.
    /// </summary>
    [BindNever]
    public List<CategoriaDto> CategoriasDisponiveis { get; set; } = [];

    /// <summary>
    /// A categoria do filtro, quando existe; a página mostra o nome e como sair do filtro.
    /// </summary>
    [BindNever]
    public CategoriaDto? CategoriaSelecionada { get; set; }

    /// <summary>
    /// Indica se a busca ou a categoria restringem a listagem.
    /// A ordenação não conta, porque não esconde notas.
    /// </summary>
    public bool PossuiFiltroAtivo
    {
        get
        {
            FiltroNotas filtro = ParaFiltro();

            return filtro.Busca is not null || filtro.CategoriaId is not null;
        }
    }

    public FiltroNotas ParaFiltro()
    {
        string? busca = string.IsNullOrWhiteSpace(Busca) ? null : Busca.Trim();

        if (busca?.Length > TamanhoMaximoBusca)
        {
            busca = busca[..TamanhoMaximoBusca];
        }

        return new FiltroNotas
        {
            Arquivadas = Arquivadas,
            Busca = busca,
            CategoriaId = Categoria,
            Ordenacao = Enum.IsDefined(Ordenacao) ? Ordenacao : OrdenacaoNotas.Prioridade
        };
    }
}
