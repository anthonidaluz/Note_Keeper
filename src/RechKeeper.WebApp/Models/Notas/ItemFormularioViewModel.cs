using System.ComponentModel.DataAnnotations;
using RechKeeper.Dominio.ModuloNota;

namespace RechKeeper.WebApp.Models.Notas;

/// <summary>
/// Uma linha da lista de tarefas no formulário (RF16). Linhas sem texto são descartadas pelo domínio.
/// </summary>
public class ItemFormularioViewModel
{
    public Guid? Id { get; set; }

    [StringLength(ItemChecklist.TamanhoMaximoTexto, ErrorMessage = "Cada item deve ter no máximo {1} caracteres.")]
    public string? Texto { get; set; }

    public bool Concluido { get; set; }
}
