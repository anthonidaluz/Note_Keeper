using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Aplicacao.Compartilhado;
using NoteKeeper.Aplicacao.ModuloNota;
using NoteKeeper.Dominio.ModuloNota;
using NoteKeeper.WebApp.Extensions;
using NoteKeeper.WebApp.Models.Notas;

namespace NoteKeeper.WebApp.Controllers;

[Route("notas")]
public class NotasController(ServicoNota servicoNota) : Controller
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

    /// <summary>
    /// Troca a cor do cartão (RF15) pelo menu de cores do próprio cartão.
    /// </summary>
    [HttpPost("cor/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DefinirCor(Guid id, Cor cor, string? urlRetorno)
    {
        Resultado resultado = await servicoNota.DefinirCorAsync(id, cor);

        return ResponderAcaoRapida(resultado, urlRetorno, id);
    }

    /// <summary>
    /// Marca ou desmarca um item da lista de tarefas (RF16) direto no cartão.
    /// </summary>
    [HttpPost("alternar-item/{id:guid}/{itemId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlternarItem(Guid id, Guid itemId, string? urlRetorno)
    {
        Resultado resultado = await servicoNota.AlternarItemAsync(id, itemId);

        return ResponderAcaoRapida(resultado, urlRetorno, id);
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
    public IActionResult Cadastrar()
    {
        return View(new FormularioNotaViewModel());
    }

    [HttpPost("cadastrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(FormularioNotaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        Resultado<Guid> resultado = await servicoNota.CadastrarAsync(ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return View(viewModel);
        }

        TempData["Sucesso"] = $"Nota \"{ExibicaoExtensions.TituloNota(viewModel.Titulo, viewModel.Descricao, PrimeiroItem(viewModel))}\" cadastrada com sucesso.";

        if (!string.IsNullOrEmpty(viewModel.UrlRetorno) && Url.IsLocalUrl(viewModel.UrlRetorno))
        {
            return LocalRedirect(viewModel.UrlRetorno);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id, string? urlRetorno)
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
            Cor = nota.Cor,
            Itens = nota.Itens
                .Select(i => new ItemFormularioViewModel { Id = i.Id, Texto = i.Texto, Concluido = i.Concluido })
                .ToList(),
            UrlRetorno = Url.IsLocalUrl(urlRetorno) ? urlRetorno : null
        };

        return View(viewModel);
    }

    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioNotaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        Resultado resultado = await servicoNota.EditarAsync(id, ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoNota.MensagemNaoEncontrada))
            {
                return RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return View(viewModel);
        }

        TempData["Sucesso"] = $"Nota \"{ExibicaoExtensions.TituloNota(viewModel.Titulo, viewModel.Descricao, PrimeiroItem(viewModel))}\" editada com sucesso.";

        if (!string.IsNullOrEmpty(viewModel.UrlRetorno) && Url.IsLocalUrl(viewModel.UrlRetorno))
        {
            return LocalRedirect(viewModel.UrlRetorno);
        }

        return RedirectToAction(nameof(Index));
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

    /// <summary>
    /// Ações feitas no próprio cartão (cor, item da lista). Pedidas pelo JavaScript (cabeçalho
    /// <c>X-Requested-With: fetch</c>), respondem sem corpo, e a página atualiza o cartão no lugar;
    /// sem JavaScript, voltam para a página de origem.
    /// </summary>
    private IActionResult ResponderAcaoRapida(Resultado resultado, string? urlRetorno, Guid id)
    {
        bool viaScript = Request.Headers["X-Requested-With"] == "fetch";

        if (!resultado.Sucesso)
        {
            return viaScript ? BadRequest(string.Join(" ", resultado.Erros)) : RedirecionarComErro(resultado);
        }

        return viaScript ? NoContent() : RedirecionarPara(urlRetorno, id);
    }

    private static string? PrimeiroItem(FormularioNotaViewModel viewModel) =>
        viewModel.Itens.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.Texto))?.Texto;

    private static DadosNotaDto ParaDados(FormularioNotaViewModel viewModel) => new(
        viewModel.Titulo,
        viewModel.Descricao,
        viewModel.Prioridade!.Value,
        viewModel.Cor,
        viewModel.Itens.Select(i => new DadosItemChecklist(i.Id, i.Texto, i.Concluido)).ToList());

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