using System.ComponentModel.DataAnnotations;

namespace SantoExpedito.Web.ViewModels;

public sealed class ClientImportViewModel
{
    [Required(ErrorMessage = "Selecione um arquivo .xlsx.")]
    public IFormFile? File { get; set; }
}
