using System.ComponentModel.DataAnnotations;
using Services.Enums;

namespace Services.Entities;

public sealed class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du produit est obligatoire.")]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [StringLength(800)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 999999999.999, ErrorMessage = "Le prix doit être positif.")]
    [Display(Name = "Prix unitaire HT (TND)")]
    public decimal UnitPriceHT { get; set; }

    [Display(Name = "Taux TVA")]
    public TvaRate TvaRate { get; set; }

    [Range(0, 999999999.999)]
    [Display(Name = "Stock")]
    public decimal StockQuantity { get; set; }

    public ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
}
