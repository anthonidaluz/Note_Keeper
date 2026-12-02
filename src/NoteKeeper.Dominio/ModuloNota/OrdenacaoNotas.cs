namespace NoteKeeper.Dominio.ModuloNota;

/// <summary>
/// Ordenações da listagem de notas (RF12).
/// </summary>
public enum OrdenacaoNotas
{
    /// <summary>Alta → Baixa; no empate, a mais recente primeiro (padrão).</summary>
    Prioridade = 0,

    /// <summary>Data de criação, da mais recente para a mais antiga.</summary>
    MaisRecentes = 1,

    /// <summary>Data de criação, da mais antiga para a mais recente.</summary>
    MaisAntigas = 2,

    /// <summary>Ordem definida pelo usuário ao arrastar os cartões, em cada coluna do quadro (padrão do quadro).</summary>
    Manual = 3
}