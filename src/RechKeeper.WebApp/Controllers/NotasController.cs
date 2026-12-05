using Microsoft.AspNetCore.Mvc;
using RechKeeper.Aplicacao.Compartilhado;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Aplicacao.ModuloNota;
using RechKeeper.Dominio.ModuloNota;
using RechKeeper.WebApp.Extensions;
using RechKeeper.WebApp.Models.Notas;

namespace RechKeeper.WebApp.Controllers;

[Route("notas")]
public class NotasController(ServicoNota servicoNota, ServicoCategoria servicoCategoria) : Controller
{
    private const string ModalEdicao = "_ModalEdicao";

    /// <summary>
    /// Pedido feito pelo <c>site.js</c> em segundo plano (cabeçalho <c>X-Requested-With: fetch</c>).
    /// </summary>
    private bool ViaScript => Request.Headers.XRequestedWith == "fetch";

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

        // Pelo JavaScript, o aviso com "Desfazer" já está na tela: responde sem corpo.
        if (ViaScript || !resultado.Sucesso)
        {
            return ResponderAcaoRapida(resultado, urlRetorno, id);
        }

        TempData["Sucesso"] = "Nota arquivada. Ela continua disponível em \"Arquivadas\".";

        return RedirecionarPara(urlRetorno, id);
    }

    [HttpPost("desarquivar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desarquivar(Guid id, string? urlRetorno)
    {
        Resultado resultado = await servicoNota.DesarquivarAsync(id);

        if (ViaScript || !resultado.Sucesso)
        {
            return ResponderAcaoRapida(resultado, urlRetorno, id);
        }

        TempData["Sucesso"] = "Nota desarquivada. Ela voltou para a listagem de notas.";

        return RedirecionarPara(urlRetorno, id);
    }

    /// <summary>
    /// Salva a ordem personalizada depois de arrastar os cartões (RF18). Só existe com JavaScript: recebe
    /// os ids do mural arrastado, na ordem nova, e responde sem corpo.
    /// </summary>
    [HttpPost("reordenar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reordenar([FromForm] List<Guid> ids)
    {
        Resultado resultado = await servicoNota.ReordenarAsync(ids);

        return resultado.Sucesso ? NoContent() : BadRequest(string.Join(" ", resultado.Erros));
    }

    /// <summary>
    /// Fixa a nota no topo do mural (RF17), pelo alfinete do cartão.
    /// </summary>
    [HttpPost("fixar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Fixar(Guid id, string? urlRetorno) =>
        ResponderAcaoRapida(await servicoNota.FixarAsync(id), urlRetorno, id);

    /// <summary>
    /// Tira a nota do topo do mural (RF17).
    /// </summary>
    [HttpPost("desafixar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Desafixar(Guid id, string? urlRetorno) =>
        ResponderAcaoRapida(await servicoNota.DesafixarAsync(id), urlRetorno, id);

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
    public async Task<IActionResult> Cadastrar(Guid? categoria)
    {
        FormularioNotaViewModel viewModel = new()
        {
            CategoriaIds = categoria is Guid id ? [id] : []
        };

        return View(await ComCategoriasAsync(viewModel));
    }

    [HttpPost("cadastrar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(FormularioNotaViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(await ComCategoriasAsync(viewModel));
        }

        Resultado<Guid> resultado = await servicoNota.CadastrarAsync(ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado);

            return View(await ComCategoriasAsync(viewModel));
        }

        // Sem aviso: a nota nova no mural já confirma o cadastro.
        if (!string.IsNullOrEmpty(viewModel.UrlRetorno) && Url.IsLocalUrl(viewModel.UrlRetorno))
        {
            return LocalRedirect(viewModel.UrlRetorno);
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Edição da nota (RF06). Pedida pelo JavaScript do mural, devolve só o formulário do modal
    /// (<c>_ModalEdicao</c>); sem JavaScript, a página de edição.
    /// </summary>
    [HttpGet("editar/{id:guid}")]
    public async Task<IActionResult> Editar(Guid id, string? urlRetorno)
    {
        Resultado<NotaDto> resultado = await servicoNota.SelecionarPorIdAsync(id);

        if (resultado.Valor is not NotaDto nota)
        {
            return ViaScript ? NotFound() : RedirecionarComErro(resultado);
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
            CategoriaIds = nota.Categorias.Select(c => c.Id).ToList(),
            UrlRetorno = Url.IsLocalUrl(urlRetorno) ? urlRetorno : null
        };

        await ComCategoriasAsync(viewModel);

        return ViaScript ? PartialView(ModalEdicao, viewModel) : View(viewModel);
    }

    [HttpPost("editar/{id:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(Guid id, FormularioNotaViewModel viewModel)
    {
        viewModel.Id = id;

        if (!ModelState.IsValid)
        {
            return await ExibirEdicaoComErrosAsync(viewModel);
        }

        Resultado resultado = await servicoNota.EditarAsync(id, ParaDados(viewModel));

        if (!resultado.Sucesso)
        {
            if (resultado.Erros.Contains(ServicoNota.MensagemNaoEncontrada))
            {
                return ViaScript ? NotFound() : RedirecionarComErro(resultado);
            }

            AdicionarErros(resultado);

            return await ExibirEdicaoComErrosAsync(viewModel);
        }

        // Sem aviso: a nota atualizada no mural já confirma. Pelo modal, o mural é atualizado no lugar.
        if (ViaScript)
        {
            return NoContent();
        }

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

        // Pelo JavaScript (excluir com "Desfazer"), responde sem corpo.
        if (ViaScript)
        {
            return resultado.Sucesso ? NoContent() : NotFound();
        }

        if (!resultado.Sucesso)
        {
            return RedirecionarComErro(resultado);
        }

        TempData["Sucesso"] = "Nota excluída com sucesso.";

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Notas do filtro e as categorias (para a caixa de criação e o nome da categoria filtrada). Uma
    /// categoria que não existe mais é ignorada, e a página mostra todas as notas.
    /// </summary>
    private async Task<ListagemNotasViewModel> CarregarListagemAsync(ListagemNotasViewModel viewModel)
    {
        viewModel.CategoriasDisponiveis = (await servicoCategoria.SelecionarTodosAsync()).Valor ?? [];
        viewModel.CategoriaSelecionada = viewModel.CategoriasDisponiveis.FirstOrDefault(c => c.Id == viewModel.Categoria);

        if (viewModel.CategoriaSelecionada is null)
        {
            viewModel.Categoria = null;
        }

        Resultado<List<NotaDto>> resultado = await servicoNota.SelecionarAsync(viewModel.ParaFiltro());

        viewModel.Notas = resultado.Valor ?? [];

        return viewModel;
    }

    /// <summary>
    /// Todas as categorias, para a escolha no formulário de nota.
    /// </summary>
    private async Task<FormularioNotaViewModel> ComCategoriasAsync(FormularioNotaViewModel viewModel)
    {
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

    /// <summary>
    /// Ações feitas no próprio cartão (cor, item da lista). Pedidas pelo JavaScript (cabeçalho
    /// <c>X-Requested-With: fetch</c>), respondem sem corpo, e a página atualiza o cartão no lugar;
    /// sem JavaScript, voltam para a página de origem.
    /// </summary>
    private IActionResult ResponderAcaoRapida(Resultado resultado, string? urlRetorno, Guid id)
    {
        if (!resultado.Sucesso)
        {
            return ViaScript ? BadRequest(string.Join(" ", resultado.Erros)) : RedirecionarComErro(resultado);
        }

        return ViaScript ? NoContent() : RedirecionarPara(urlRetorno, id);
    }

    /// <summary>
    /// Formulário de edição de volta com as mensagens: no modal, só o trecho, com status 422, para o
    /// JavaScript trocar o conteúdo sem fechar; sem JavaScript, a página inteira.
    /// </summary>
    private async Task<IActionResult> ExibirEdicaoComErrosAsync(FormularioNotaViewModel viewModel)
    {
        await ComCategoriasAsync(viewModel);

        if (!ViaScript)
        {
            return View(viewModel);
        }

        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;

        return PartialView(ModalEdicao, viewModel);
    }

    private static string? PrimeiroItem(FormularioNotaViewModel viewModel) =>
        viewModel.Itens.FirstOrDefault(i => !string.IsNullOrWhiteSpace(i.Texto))?.Texto;

    private static DadosNotaDto ParaDados(FormularioNotaViewModel viewModel) => new(
        viewModel.Titulo,
        viewModel.Descricao,
        viewModel.Prioridade!.Value,
        viewModel.Cor,
        viewModel.Itens.Select(i => new DadosItemChecklist(i.Id, i.Texto, i.Concluido)).ToList(),
        viewModel.CategoriaIds);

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