using NoteKeeper.Aplicacao.ModuloNota;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Uma opção de "Mover para…": o valor enviado (id da categoria ou "sem") e o nome exibido.
/// </summary>
public sealed record DestinoMovimentacao(string Valor, string Nome);

/// <summary>
/// Dados de uma coluna do quadro para as views <c>_Coluna</c> e <c>_CartaoQuadro</c>.
/// </summary>
public sealed record ColunaQuadroViewModel(ColunaDto Coluna, IReadOnlyList<DestinoMovimentacao> Destinos, string UrlRetorno)
{
    /// <summary>Prefixo único para os ids dos campos da coluna.</summary>
    public string Chave => Coluna.CategoriaId?.ToString("N") ?? ListagemNotasViewModel.ValorSemCategoria;

    /// <summary>Valor da coluna nos formulários e no HTML (id da categoria ou "sem").</summary>
    public string Valor => Coluna.CategoriaId?.ToString() ?? ListagemNotasViewModel.ValorSemCategoria;
}

public sealed record CartaoQuadroViewModel(NotaDto Nota, ColunaQuadroViewModel Coluna);
