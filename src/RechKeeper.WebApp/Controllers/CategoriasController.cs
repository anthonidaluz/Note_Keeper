using Microsoft.AspNetCore.Mvc;
using RechKeeper.Aplicacao.Compartilhado;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;
using RechKeeper.WebApp.Models.Categorias;

namespace RechKeeper.WebApp.Controllers;

/// <summary>
/// Categorias (RF01–RF04), na mesma linguagem das notas: caixa "Criar uma categoria…", mural de
/// cartões, cor pelo ícone de paleta e edição em modal.
/// </summary>
[Route("categorias")]
public class CategoriasController(ServicoCategoria servicoCategoria) : Controller
{
    private const string ModalEdicao = "_ModalCategoria";

    /// <summary>
    /// Pedido feito pelo <c>site.js</c> em segundo plano (cabeçalho <c>X-Requested-With: fetch</c>).
    /// </summary>
    private bool ViaScript => Request.Headers.XRequestedWith == "fetch";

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

        Resultado<Guid> resultado = await servicoCategoria.CadastrarAsync(ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return View(viewModel);
        }

        // Sem aviso: a categoria nova no mural já confirma.
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Edição da categoria (RF02). Pedida pelo JavaScript do mural, devolve só o formulário do modal;
    /// sem JavaScript, a página de edição.
    /// </summary>
    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id)
    {
        Resultado<CategoriaDto> resultado = await servicoCategoria.SelecionarPorIdAsync(id);

        if (resultado.Valor is not CategoriaDto categoria)
        {
            return ViaScript ? NotFound() : RedirecionarComErro(resultado);
        }

        FormularioCategoriaViewModel viewModel = new()
        {
            Id = categoria.Id,
            Titulo = categoria.Titulo,
            Cor = categoria.Cor,
            QuantidadeNotas = categoria.QuantidadeNotas
        };

        return ViaScript ? PartialView(ModalEdicao, viewModel) : View(viewModel);
    }

    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioCategoriaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return await ExibirEdicaoComErrosAsync(viewModel);
        }

        Resultado resultado = await servicoCategoria.EditarAsync(id, ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoCategoria.MensagemNaoEncontrada))
            {
                return ViaScript ? NotFound() : RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return await ExibirEdicaoComErrosAsync(viewModel);
        }

        // Sem aviso; pelo modal, o mural é atualizado no lugar.
        return ViaScript ? NoContent() : RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Troca a cor do cartão da categoria pelo ícone de paleta. Pedida pelo JavaScript, responde sem corpo
    /// e o cartão muda no lugar; sem JavaScript, volta para o mural.
    /// </summary>
    [HttpPost("cor/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DefinirCor(Guid id, Cor cor)
    {
        Resultado resultado = await servicoCategoria.DefinirCorAsync(id, cor);

        if (!resultado.Sucesso)
        {
            return ViaScript ? BadRequest(string.Join(" ", resultado.Erros)) : RedirecionarComErro(resultado);
        }

        return ViaScript ? NoContent() : RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Salva a ordem das categorias depois de arrastar os cartões (RF18). Só existe com JavaScript.
    /// </summary>
    [HttpPost("reordenar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reordenar([FromForm] List<Guid> ids)
    {
        Resultado resultado = await servicoCategoria.ReordenarAsync(ids);

        return resultado.Sucesso ? NoContent() : BadRequest(string.Join(" ", resultado.Erros));
    }

    /// <summary>
    /// Confirmação da exclusão (RF03), com a quantidade de notas que perdem a categoria (RN07).
    /// </summary>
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

        // Pelo JavaScript (excluir com "Desfazer"), responde sem corpo.
        if (ViaScript)
        {
            return resultado.Sucesso ? NoContent() : NotFound();
        }

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Categoria excluída. As notas dela continuam, só sem essa categoria.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Formulário de edição de volta com as mensagens: no modal, só o trecho, com status 422; sem
    /// JavaScript, a página inteira. A quantidade de notas é recarregada para o aviso de exclusão.
    /// </summary>
    private async Task<IActionResult> ExibirEdicaoComErrosAsync(FormularioCategoriaViewModel viewModel)
    {
        if (viewModel.Id is Guid id && (await servicoCategoria.SelecionarPorIdAsync(id)).Valor is CategoriaDto atual)
        {
            viewModel.QuantidadeNotas = atual.QuantidadeNotas;
        }

        if (!ViaScript)
        {
            return View(viewModel);
        }

        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

        return PartialView(ModalEdicao, viewModel);
    }

    private static DadosCategoriaDto ParaDados(FormularioCategoriaViewModel viewModel) =>
        new(viewModel.Titulo, viewModel.Cor);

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
