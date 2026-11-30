using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.WebApp.Models.Home;

namespace NoteKeeper.WebApp.Controllers;

public class HomeController(ServicoNota servicoNota, ServicoCategoria servicoCategoria) : Controller
{
    public async Task<IActionResult> Index()
    {
        Resultado<List<NotaDto>> ativas = await servicoNota.SelecionarAsync();
        Resultado<List<NotaDto>> arquivadas = await servicoNota.SelecionarAsync(new FiltroNotas { Arquivadas = true });
        Resultado<List<CategoriaDto>> categorias = await servicoCategoria.SelecionarTodosAsync();

        // A ordenação padrão já traz prioridade alta primeiro e, no empate, as mais recentes.
        List<NotaDto> prioridadeAlta = (ativas.Valor ?? []).Where(n => n.Prioridade == Prioridade.Alta).ToList();

        InicioViewModel viewModel = new()
        {
            NotasAtivas = ativas.Valor?.Count ?? 0,
            NotasArquivadas = arquivadas.Valor?.Count ?? 0,
            Categorias = categorias.Valor?.Count ?? 0,
            TotalPrioridadeAlta = prioridadeAlta.Count,
            Destaques = prioridadeAlta.Take(InicioViewModel.QuantidadeDestaques).ToList()
        };

        return View(viewModel);
    }
}
