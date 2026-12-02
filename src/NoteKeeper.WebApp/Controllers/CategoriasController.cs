using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.WebApp.Extensions;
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

    /// <summary>
    /// Cria uma categoria (coluna do quadro). O nome é opcional (RN03). Vindo do quadro (<c>UrlRetorno</c>),
    /// volta para ele, inclusive em caso de erro, com o aviso correspondente.
    /// </summary>
    [HttpPost("cadastrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(FormularioCategoriaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return VoltarComErroOuFormulario(viewModel);
        }

        Resultado<Guid> resultado = await servicoCategoria.CadastrarAsync(viewModel.Titulo);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return VoltarComErroOuFormulario(viewModel);
        }

        TempData["Sucesso"] = $"Coluna \"{ExibicaoExtensions.NomeCategoria(viewModel.Titulo)}\" criada.";

        return VoltarPara(viewModel.UrlRetorno);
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

    /// <summary>
    /// Renomeia a categoria; vazio deixa a coluna "Sem nome". Também usado pelo cabeçalho editável do quadro.
    /// </summary>
    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioCategoriaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return VoltarComErroOuFormulario(viewModel);
        }

        Resultado resultado = await servicoCategoria.EditarAsync(id, viewModel.Titulo);

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoCategoria.MensagemNaoEncontrada))
            {
                return RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return VoltarComErroOuFormulario(viewModel);
        }

        TempData["Sucesso"] = $"Coluna renomeada para \"{ExibicaoExtensions.NomeCategoria(viewModel.Titulo)}\".";

        return VoltarPara(viewModel.UrlRetorno);
    }

    /// <summary>
    /// Reordena as colunas do quadro (arrastar pelo cabeçalho). Recebe os ids de todas as categorias na nova ordem.
    /// </summary>
    [HttpPost("reordenar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reordenar([FromBody] List<Guid>? ids)
    {
        Resultado resultado = await servicoCategoria.ReordenarAsync(ids ?? []);

        if (!resultado.Sucesso)
        {
            return BadRequest(new { mensagem = string.Join(" ", resultado.Erros) });
        }

        return NoContent();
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

    /// <summary>
    /// Vindo do quadro, volta para ele com o erro num aviso; senão, mostra o formulário com os erros.
    /// </summary>
    private IActionResult VoltarComErroOuFormulario(FormularioCategoriaViewModel viewModel)
    {
        if (EhUrlLocal(viewModel.UrlRetorno))
        {
            TempData["Erro"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Distinct());

            return LocalRedirect(viewModel.UrlRetorno!);
        }

        return View(viewModel);
    }

    /// <summary>
    /// Evita open redirect: só volta para URLs locais.
    /// </summary>
    private IActionResult VoltarPara(string? urlRetorno)
    {
        return EhUrlLocal(urlRetorno) ? LocalRedirect(urlRetorno!) : RedirectToAction(nameof(Index));
    }

    private bool EhUrlLocal(string? url) => !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url);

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
