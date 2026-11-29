using NoteKeeper.Dominio.Compartilhado;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.ModuloCategoria;

public class Categoria : EntidadeBase
{
    public const int TamanhoMinimoTitulo = 2;
    public const int TamanhoMaximoTitulo = 50;

    public string Titulo { get; private set; } = string.Empty;

    public List<Nota> Notas { get; private set; } = [];

    protected Categoria() { }

    public Categoria(string titulo)
    {
        DefinirTitulo(titulo);
    }

    public void Atualizar(string titulo)
    {
        DefinirTitulo(titulo);
    }

    public override List<string> Validar()
    {
        List<string> erros = [];

        if (string.IsNullOrWhiteSpace(Titulo))
        {
            erros.Add("O título é obrigatório.");
        }
        else if (Titulo.Length is < TamanhoMinimoTitulo or > TamanhoMaximoTitulo)
        {
            erros.Add($"O título deve ter entre {TamanhoMinimoTitulo} e {TamanhoMaximoTitulo} caracteres.");
        }

        return erros;
    }

    private void DefinirTitulo(string? titulo)
    {
        Titulo = titulo?.Trim() ?? string.Empty;
    }
}