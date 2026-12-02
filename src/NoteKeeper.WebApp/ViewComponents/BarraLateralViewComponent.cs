using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.ViewComponents;

/// <summary>
/// Índice lateral: seções do app e categorias como atalho de filtro (RF10).
/// Na visão "Arquivadas", os atalhos filtram as arquivadas (RF13).
/// </summary>
public class BarraLateralViewComponent(
    ServicoCategoria servicoCategoria,
    ILogger<BarraLateralViewComponent> logger) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        string? controlador = RouteData.Values["controller"]?.ToString();
        string? acao = RouteData.Values["action"]?.ToString();

        BarraLateralViewModel viewModel = new()
        {
            Categorias = await CarregarCategoriasAsync(),
            Secao = (controlador, acao) switch
            {
                ("Notas", "Arquivadas") => SecaoAtual.Arquivadas,
                ("Notas", "Index") => SecaoAtual.Notas,
                ("Notas", _) => SecaoAtual.NotaAberta,
                ("Categorias", _) => SecaoAtual.Categorias,
                _ => SecaoAtual.Nenhuma
            },
            CategoriaSelecionada = Request.Query["categoria"].ToString(),
            UrlAtual = $"{Request.Path}{Request.QueryString}"
        };

        return View(viewModel);
    }

    /// <summary>
    /// O índice aparece em todas as páginas, inclusive na de erro: se o banco falhar,
    /// mostra o menu sem as categorias em vez de derrubar a página inteira.
    /// </summary>
    private async Task<List<CategoriaDto>> CarregarCategoriasAsync()
    {
        try
        {
            Resultado<List<CategoriaDto>> categorias = await servicoCategoria.SelecionarTodosAsync();

            return categorias.Valor ?? [];
        }
        catch (Exception excecao)
        {
            logger.LogError(excecao, "Não foi possível carregar as categorias do índice lateral.");

            return [];
        }
    }
}
