using System.ComponentModel.DataAnnotations;

namespace NoteKeeper.WebApp.Models.Categorias;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Categoria.Validar()</c> (RN01, RN03).
/// </summary>
public class FormularioCategoriaViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "O título deve ter entre {2} e {1} caracteres.")]
    public string Titulo { get; set; } = string.Empty;
}