using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.WebApp.Extensions;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.Controllers;

[Route("notas")]
public class NotasController(ServicoNota servicoNota, ServicoCategoria servicoCategoria) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListagemNotasViewModel viewModel)
    {
        viewModel.Arquivadas = false;

        return View(await CarregarListagemAsync(viewModel));
    }

    [HttpGet("arquivadas")]
    public async Task<IActionResult> Arquivadas([FromQuery] ListagemNotasViewModel viewModel)
    {
        viewModel.Arquivadas = true;

        return View(await CarregarListagemAsync(viewModel));
    }

    [HttpPost("arquivar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Arquivar(Guid id, string? urlRetorno)
    {
        Resultado resultado = await servicoNota.ArquivarAsync(id);

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Nota arquivada. Ela continua disponível em \"Arquivadas\".";

        return RedirecionarPara(urlRetorno, id);
    }

    [HttpPost("desarquivar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desarquivar(Guid id, string? urlRetorno)
    {
        Resultado resultado = await servicoNota.DesarquivarAsync(id);

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Nota desarquivada. Ela voltou para a listagem de notas.";

        return RedirecionarPara(urlRetorno, id);
    }

    [HttpGet("detalhes/{id:guid}")]
    public async Task<IActionResult> Detalhes(Guid id)
    {
        Resultado<NotaDto> resultado = await servicoNota.SelecionarPorIdAsync(id);

        if (resultado.Valor is not NotaDto nota)
        {
            return RedirecionarComErro(resultado);
        }

        return View(nota);
    }

    [HttpGet("cadastrar")]
    public async Task<IActionResult> Cadastrar()
    {
        FormularioNotaViewModel viewModel = new();

        await CarregarCategoriasAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("cadastrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(FormularioNotaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return await FormularioComErrosAsync(viewModel);
        }

        Resultado<Guid> resultado = await servicoNota.CadastrarAsync(ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return await FormularioComErrosAsync(viewModel);
        }

        TempData["Sucesso"] = $"Nota \"{ExibicaoExtensions.TituloNota(viewModel.Titulo, viewModel.Descricao)}\" cadastrada com sucesso.";

        if (!string.IsNullOrEmpty(viewModel.UrlRetorno) && Url.IsLocalUrl(viewModel.UrlRetorno))
        {
            return LocalRedirect(viewModel.UrlRetorno);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id)
    {
        Resultado<NotaDto> resultado = await servicoNota.SelecionarPorIdAsync(id);

        if (resultado.Valor is not NotaDto nota)
        {
            return RedirecionarComErro(resultado);
        }

        FormularioNotaViewModel viewModel = new()
        {
            Id = nota.Id,
            Titulo = nota.Titulo,
            Descricao = nota.Descricao,
            Prioridade = nota.Prioridade,
            CategoriasSelecionadas = nota.Categorias.Select(c => c.Id).ToList()
        };

        await CarregarCategoriasAsync(viewModel);

        return View(viewModel);
    }

    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioNotaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return await FormularioComErrosAsync(viewModel);
        }

        Resultado resultado = await servicoNota.EditarAsync(id, ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoNota.MensagemNaoEncontrada))
            {
                return RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return await FormularioComErrosAsync(viewModel);
        }

        TempData["Sucesso"] = $"Nota \"{ExibicaoExtensions.TituloNota(viewModel.Titulo, viewModel.Descricao)}\" editada com sucesso.";

        return RedirectToAction(nameof(Detalhes), new { id });
    }

    [HttpGet("excluir/{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        Resultado<NotaDto> resultado = await servicoNota.SelecionarPorIdAsync(id);

        if (resultado.Valor is not NotaDto nota)
        {
            return RedirecionarComErro(resultado);
        }

        return View(nota);
    }

    [HttpPost("excluir/{id:guid}")]
    [ValidateAntiForgeryToken]
    [ActionName(nameof(Excluir))]
    public async Task<IActionResult> ConfirmarExclusao(Guid id)
    {
        Resultado resultado = await servicoNota.ExcluirAsync(id);

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Nota excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<ListagemNotasViewModel> CarregarListagemAsync(ListagemNotasViewModel viewModel)
    {
        Resultado<List<NotaDto>> resultado = await servicoNota.SelecionarAsync(viewModel.ParaFiltro());

        viewModel.Notas = resultado.Valor ?? [];
        viewModel.CategoriasDisponiveis = (await servicoCategoria.SelecionarTodosAsync()).Valor ?? [];

        return viewModel;
    }

    /// <summary>
    /// Volta para a página de origem (mantendo filtros) se for uma URL local; senão, para os detalhes.
    /// Evita open redirect com <see cref="IUrlHelper.IsLocalUrl"/>.
    /// </summary>
    private IActionResult RedirecionarPara(string? urlRetorno, Guid id)
    {
        if (!string.IsNullOrEmpty(urlRetorno) && Url.IsLocalUrl(urlRetorno))
        {
            return LocalRedirect(urlRetorno);
        }

        return RedirectToAction(nameof(Detalhes), new { id });
    }

    private static DadosNotaDto ParaDados(FormularioNotaViewModel viewModel) => new(
        viewModel.Titulo,
        viewModel.Descricao,
        viewModel.Prioridade!.Value,
        viewModel.CategoriasSelecionadas);

    private async Task CarregarCategoriasAsync(FormularioNotaViewModel viewModel)
    {
        Resultado<List<CategoriaDto>> resultado = await servicoCategoria.SelecionarTodosAsync();

        viewModel.CategoriasDisponiveis = resultado.Valor ?? [];
    }

    private async Task<ViewResult> FormularioComErrosAsync(FormularioNotaViewModel viewModel)
    {
        await CarregarCategoriasAsync(viewModel);

        return View(viewModel);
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