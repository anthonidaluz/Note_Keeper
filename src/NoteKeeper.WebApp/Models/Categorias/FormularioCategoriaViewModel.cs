using System.ComponentModel.DataAnnotations;
using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models.Categorias;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Categoria.Validar()</c> (RN03) e no serviço (RN04).
/// </summary>
public class FormularioCategoriaViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "Nome")]
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(Categoria.TamanhoMaximoTitulo, MinimumLength = Categoria.TamanhoMinimoTitulo,
        ErrorMessage = "O nome da categoria deve ter entre {2} e {1} caracteres.")]
    public string? Titulo { get; set; }

    [Display(Name = "Cor")]
    public Cor Cor { get; set; } = Cor.Padrao;

    /// <summary>
    /// Quantidade de notas ativas da categoria, mostrada na edição. Não vem do formulário.
    /// </summary>
    public int QuantidadeNotas { get; set; }
}
