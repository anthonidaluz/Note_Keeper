using Microsoft.AspNetCore.Mvc;

namespace NoteKeeper.WebApp.Controllers;

/// <summary>
/// A página inicial é a própria lista de notas, com a caixa "Criar uma nota…" no topo.
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction(nameof(NotasController.Index), "Notas");
    }
}
