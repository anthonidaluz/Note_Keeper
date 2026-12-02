using NoteKeeper.Aplicacao.ModuloCategoria;

namespace NoteKeeper.WebApp.Models.Notas;

public enum SecaoAtual
{
    Nenhuma,
    Notas,
    Arquivadas,
    NotaAberta,
    Categorias
}

public sealed class BarraLateralViewModel
{
    public List<CategoriaDto> Categorias { get; init; } = [];

    public SecaoAtual Secao { get; init; }

    /// <summary>Valor de <c>?categoria=</c> da página atual (id, "sem" ou vazio).</summary>
    public string CategoriaSelecionada { get; init; } = string.Empty;

    /// <summary>Página atual (caminho + query), para "+ Nova categoria" voltar ao mesmo lugar.</summary>
    public string UrlAtual { get; init; } = "/notas";

    /// <summary>Os atalhos de categoria filtram a lista em que a pessoa está: ativas ou arquivadas.</summary>
    public string AcaoDosFiltros => Secao == SecaoAtual.Arquivadas ? "Arquivadas" : "Index";

    public bool ListaAtiva(SecaoAtual secao) => Secao == secao && string.IsNullOrEmpty(CategoriaSelecionada);

    public bool CategoriaAtiva(string valor) =>
        Secao is SecaoAtual.Notas or SecaoAtual.Arquivadas
        && string.Equals(CategoriaSelecionada, valor, StringComparison.OrdinalIgnoreCase);
}
