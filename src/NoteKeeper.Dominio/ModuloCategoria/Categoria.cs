using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.ModuloCategoria;

/// <summary>
/// Categoria de notas; no quadro, cada categoria é uma coluna. O título é opcional (RN03):
/// uma categoria sem título aparece como "Sem nome" e continua selecionável.
/// </summary>
public class Categoria : EntidadeBase
{
    public const int TamanhoMaximoTitulo = 50;

    public string Titulo { get; private set; } = string.Empty;

    /// <summary>
    /// Ordem da coluna no quadro. Nasce com o instante atual (em ticks), o que a põe no fim;
    /// reordenar as colunas regrava 0..n-1.
    /// </summary>
    public long Posicao { get; private set; } = DateTime.UtcNow.Ticks;

    public List<Nota> Notas { get; private set; } = [];

    protected Categoria() { }

    public Categoria(string? titulo)
    {
        DefinirTitulo(titulo);
    }

    public bool PossuiTitulo => Titulo.Length > 0;

    public void Atualizar(string? titulo)
    {
        DefinirTitulo(titulo);
    }

    public void DefinirPosicao(long posicao)
    {
        Posicao = posicao;
    }

    public override List<string> Validar()
    {
        List<string> erros = [];

        if (Titulo.Length > TamanhoMaximoTitulo)
        {
            erros.Add($"O título deve ter no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        return erros;
    }

    private void DefinirTitulo(string? titulo)
    {
        Titulo = titulo?.Trim() ?? string.Empty;
    }
}
