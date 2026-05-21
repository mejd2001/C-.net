using System.ComponentModel.DataAnnotations;
using Services.Enums;

namespace Services.Entities;

public sealed class InvoiceLine
{
    public int Id { get; set; }

    public int InvoiceId { get; set; }
    public Invoice? Invoice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Sélectionnez un produit.")]
    [Display(Name = "Produit")]
    public int ProductId { get; set; }
    public Product? Product { get; set; }

    [Range(0.001, 999999999.999, ErrorMessage = "La quantité doit être supérieure à zéro.")]
    [Display(Name = "Quantité")]
    public decimal Quantity { get; set; }

    [Range(0, 999999999.999)]
    [Display(Name = "Prix unitaire HT")]
    public decimal UnitPriceHT { get; set; }

    [Display(Name = "TVA")]
    public TvaRate TvaRate { get; set; }
}
