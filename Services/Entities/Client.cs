using System.ComponentModel.DataAnnotations;

namespace Services.Entities;

public sealed class Client
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    [StringLength(200, MinimumLength = 2)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [StringLength(400)]
    [Display(Name = "Adresse")]
    public string Address { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Matricule fiscal")]
    public string TaxId { get; set; } = string.Empty;

    [StringLength(50)]
    [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
    [Display(Name = "Téléphone")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(200)]
    [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
