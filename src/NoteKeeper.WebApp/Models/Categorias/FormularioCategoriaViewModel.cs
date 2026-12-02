using System.ComponentModel.DataAnnotations;
using NoteKeeper.Dominio.ModuloCategoria;

namespace NoteKeeper.WebApp.Models.Categorias;

/// <summary>
/// Validação no cliente; a regra definitiva fica em <c>Categoria.Validar()</c> (RN03, RN04).
/// O nome é opcional: sem nome, a categoria aparece como "Sem nome".
/// </summary>
public class FormularioCategoriaViewModel
{
    public Guid? Id { get; set; }

    [Display(Name = "Nome")]
    [StringLength(Categoria.TamanhoMaximoTitulo, ErrorMessage = "O nome deve ter no máximo {1} caracteres.")]
    public string? Titulo { get; set; }

    /// <summary>
    /// Página para onde voltar depois de salvar (ex.: a barra lateral). Só URLs locais são aceitas.
    /// </summary>
    public string? UrlRetorno { get; set; }
}
