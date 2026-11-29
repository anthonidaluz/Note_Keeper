using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Nota.Validar()</c> (RN01, RN02).
/// </summary>
public class FormularioNotaViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O título deve ter entre {2} e {1} caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [StringLength(1000, ErrorMessage = "A descrição deve ter no máximo {1} caracteres.")]
    public string? Descricao { get; set; }

    [Display(Name = "Prioridade")]
    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    public Prioridade? Prioridade { get; set; } = Dominio.ModuloNota.Prioridade.Media;

    [Display(Name = "Categorias")]
    public List<Guid> CategoriasSelecionadas { get; set; } = [];

    /// <summary>
    /// Categorias que já existem, exibidas como checkboxes (RN10). Não vem do formulário.
    /// </summary>
    [ValidateNever]
    public List<CategoriaDto> CategoriasDisponiveis { get; set; } = [];
}