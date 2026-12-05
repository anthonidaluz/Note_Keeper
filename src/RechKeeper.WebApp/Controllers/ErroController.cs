using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RechKeeper.WebApp.Models.Erros;

namespace RechKeeper.WebApp.Controllers;

/// <summary>
/// Páginas de erro amigáveis. Atende qualquer método HTTP porque a re-execução mantém o método original
/// (ex.: um POST sem token antiforgery chega aqui como POST com status 400).
/// </summary>
[Route("erro")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErroController : Controller
{
    [Route("")]
    public IActionResult Index()
    {
        return Exibir(StatusCodes.Status500InternalServerError);
    }

    [Route("{codigo:int}")]
    public IActionResult CodigoStatus(int codigo)
    {
        bool reexecutado = HttpContext.Features.Get<IStatusCodeReExecuteFeature>() is not null;

        // Acesso direto (ex.: /erro/200) não pode devolver um status qualquer: só aceita códigos de erro.
        if (!reexecutado && codigo is < 400 or > 599)
        {
            codigo = StatusCodes.Status404NotFound;
        }

        return Exibir(codigo);
    }

    private ViewResult Exibir(int codigo)
    {
        Response.StatusCode = codigo;

        string idRequisicao = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        return View("Index", ErroViewModel.Para(codigo, idRequisicao));
    }
}
