using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.WebApp.Models.Categorias;

namespace NoteKeeper.WebApp.Controllers;

[Route("categorias")]
public class CategoriasController(ServicoCategoria servicoCategoria) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        Resultado<List<CategoriaDto>> resultado = await servicoCategoria.SelecionarTodosAsync();

        return View(resultado.Valor ?? []);
    }

    [HttpGet("cadastrar")]
    public IActionResult Cadastrar()
    {
        return View(new FormularioCategoriaViewModel());
    }

    [HttpPost("cadastrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(FormularioCategoriaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        Resultado<Guid> resultado = await servicoCategoria.CadastrarAsync(viewModel.Titulo);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return View(viewModel);
        }

        TempData["Sucesso"] = $"Categoria \"{viewModel.Titulo.Trim()}\" cadastrada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id)
    {
        Resultado<CategoriaDto> resultado = await servicoCategoria.SelecionarPorIdAsync(id);

        if (resultado.Valor is not CategoriaDto categoria)
        {
            return RedirecionarComErro(resultado);
        }

        return View(new FormularioCategoriaViewModel { Id = categoria.Id, Titulo = categoria.Titulo });
    }

    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioCategoriaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        Resultado resultado = await servicoCategoria.EditarAsync(id, viewModel.Titulo);

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoCategoria.MensagemNaoEncontrada))
            {
                return RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return View(viewModel);
        }

        TempData["Sucesso"] = $"Categoria \"{viewModel.Titulo.Trim()}\" editada com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("excluir/{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        Resultado<CategoriaDto> resultado = await servicoCategoria.SelecionarPorIdAsync(id);

        if (resultado.Valor is not CategoriaDto categoria)
        {
            return RedirecionarComErro(resultado);
        }

        return View(categoria);
    }

    [HttpPost("excluir/{id:guid}")]
    [ValidateAntiForgeryToken]
    [ActionName(nameof(Excluir))]
    public async Task<IActionResult> ConfirmarExclusao(Guid id)
    {
        Resultado resultado = await servicoCategoria.ExcluirAsync(id);

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Categoria excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    private void AdicionarErros(Resultado resultado)
    {
        foreach (string erro in resultado.Erros)
        {
            ModelState.AddModelError(string.Empty, erro);
        }
    }

    private RedirectToActionResult RedirecionarComErro(Resultado resultado)
    {
        TempData["Erro"] = string.Join(" ", resultado.Erros);

        return RedirectToAction(nameof(Index));
    }
}