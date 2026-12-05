using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RechKeeper.Aplicacao.ModuloCategoria;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.WebApp.Models.Notas;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Nota.Validar()</c> (RN01, RN02).
/// Título, descrição e lista são opcionais, mas a nota precisa de pelo menos um deles.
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

    [Display(Name = "Cor")]
    public Cor Cor { get; set; } = Cor.Padrao;

    /// <summary>
    /// Lista de tarefas (RF16), na ordem em que aparece no formulário.
    /// </summary>
    public List<ItemFormularioViewModel> Itens { get; set; } = [];

    /// <summary>
    /// Categorias escolhidas (RN05). Nenhuma marcada chega como lista vazia: a nota fica sem categoria.
    /// </summary>
    public List<Guid> CategoriaIds { get; set; } = [];

    /// <summary>
    /// Todas as categorias, para a escolha no formulário. Carregadas pelo controller.
    /// </summary>
    [BindNever]
    public List<CategoriaDto> CategoriasDisponiveis { get; set; } = [];

    /// <summary>
    /// Página para onde voltar depois de salvar (ex.: a lista, com os filtros). Só URLs locais são aceitas.
    /// </summary>
    public string? UrlRetorno { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrWhiteSpace(Titulo)
            && string.IsNullOrWhiteSpace(Descricao)
            && Itens.TrueForAll(i => string.IsNullOrWhiteSpace(i.Texto)))
        {
            yield return new ValidationResult(Nota.MensagemTituloOuDescricao, [nameof(Titulo)]);
        }
    }
}
