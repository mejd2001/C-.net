using System.ComponentModel.DataAnnotations;
using Services.Enums;

namespace Services.Entities;

public sealed class Invoice
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    [Display(Name = "Numéro")]
    public string Number { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "Sélectionnez un client.")]
    [Range(1, int.MaxValue, ErrorMessage = "Sélectionnez un client.")]
    [Display(Name = "Client")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    [Range(0, 999999999.999)]
    [Display(Name = "Timbre fiscal (TND)")]
    public decimal TimbreFiscal { get; set; }

    [Display(Name = "Statut")]
    public InvoiceStatus Status { get; set; }

    public ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
}
