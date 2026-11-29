using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.Controllers;

[Route("notas")]
public class NotasController(ServicoNota servicoNota, ServicoCategoria servicoCategoria) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] ListagemNotasViewModel viewModel)
    {
        Resultado<List<NotaDto>> resultado = await servicoNota.SelecionarAsync(viewModel.ParaFiltro());

        viewModel.Notas = resultado.Valor ?? [];
        viewModel.CategoriasDisponiveis = (await servicoCategoria.SelecionarTodosAsync()).Valor ?? [];

        return View(viewModel);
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

        TempData["Sucesso"] = $"Nota \"{viewModel.Titulo.Trim()}\" cadastrada com sucesso.";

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

        TempData["Sucesso"] = $"Nota \"{viewModel.Titulo.Trim()}\" editada com sucesso.";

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