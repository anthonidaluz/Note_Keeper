using Microsoft.AspNetCore.Mvc;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.ViewComponents;

/// <summary>
/// Barra superior: busca de notas presente em todas as páginas (RF11).
/// </summary>
public class BarraSuperiorViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        BarraSuperiorViewModel viewModel = BarraSuperiorViewModel.Para(
            RouteData.Values["controller"]?.ToString(),
            RouteData.Values["action"]?.ToString(),
            chave => Request.Query[chave].ToString());

        return View(viewModel);
    }
}
