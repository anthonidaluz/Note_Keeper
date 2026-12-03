using Microsoft.AspNetCore.Mvc;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.ViewComponents;

/// <summary>
/// Header numa linha só: a marca e as seções Notas, Categorias e Arquivadas.
/// </summary>
public class BarraSuperiorViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        BarraSuperiorViewModel viewModel = BarraSuperiorViewModel.Para(
            RouteData.Values["controller"]?.ToString(),
            RouteData.Values["action"]?.ToString());

        return View(viewModel);
    }
}
