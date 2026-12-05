using Microsoft.AspNetCore.Mvc;
using RechKeeper.WebApp.Models.Notas;

namespace RechKeeper.WebApp.ViewComponents;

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
