namespace RechKeeper.WebApp.Models.Erros;

public sealed record ErroViewModel(int Codigo, string Titulo, string Mensagem, string Icone, string? IdRequisicao)
{
    public static ErroViewModel Para(int codigo, string? idRequisicao)
    {
        return codigo switch
        {
            StatusCodes.Status404NotFound => new(codigo, "Página não encontrada",
                "O endereço acessado não existe ou o conteúdo foi removido.", "bi-signpost-split", idRequisicao),
            StatusCodes.Status400BadRequest => new(codigo, "Requisição inválida",
                "Não foi possível processar a solicitação. Recarregue a página e tente novamente.", "bi-exclamation-diamond", idRequisicao),
            StatusCodes.Status405MethodNotAllowed => new(codigo, "Operação não permitida",
                "Esta ação não pode ser feita por este caminho. Use os botões da aplicação.", "bi-slash-circle", idRequisicao),
            >= 500 => new(codigo, "Algo deu errado",
                "Ocorreu um erro inesperado ao processar sua solicitação. Tente novamente em instantes.", "bi-bug", idRequisicao),
            _ => new(codigo, "Não foi possível concluir a solicitação",
                "Verifique o endereço e tente novamente.", "bi-exclamation-triangle", idRequisicao)
        };
    }
}
