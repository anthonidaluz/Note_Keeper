using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using NoteKeeper.Aplicacao.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.WebApp.Models.Notas;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Nota.Validar()</c> (RN01, RN02).
/// Título e descrição são opcionais, mas a nota precisa de pelo menos um dos dois.
/// </summary>
public class FormularioNotaViewModel : IValidatableObject
{
    public Guid? Id { get; set; }

    [Display(Name = "Título")]
    [StringLength(Nota.TamanhoMaximoTitulo, ErrorMessage = "O título deve ter no máximo {1} caracteres.")]
    public string? Titulo { get; set; }

    [Display(Name = "Descrição")]
    [StringLength(Nota.TamanhoMaximoDescricao, ErrorMessage = "A descrição deve ter no máximo {1} caracteres.")]
    public string? Descricao { get; set; }

    [Display(Name = "Prioridade")]
    [Required(ErrorMessage = "A prioridade é obrigatória.")]
    public Prioridade? Prioridade { get; set; } = Dominio.ModuloNota.Prioridade.Media;

    [Display(Name = "Categorias")]
    public List<Guid> CategoriasSelecionadas { get; set; } = [];

    /// <summary>
    /// Página para onde voltar depois de salvar (ex.: o quadro, com os filtros). Só URLs locais são aceitas.
    /// </summary>
    public string? UrlRetorno { get; set; }

    /// <summary>
    /// Categorias que já existem, exibidas como opções (RN10). Não vem do formulário.
    /// </summary>
    [ValidateNever]
    public List<CategoriaDto> CategoriasDisponiveis { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Titulo) && string.IsNullOrWhiteSpace(Descricao))
        {
            yield return new ValidationResult(Nota.MensagemTituloOuDescricao, [nameof(Titulo)]);
        }
    }
}
