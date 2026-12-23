using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public class Consultation
{
    public int Id { get; set; }

    [Display(Name = "Date et heure")]
    [Required(ErrorMessage = "La date est obligatoire.")]
    public DateTime DateHeure { get; set; } = DateTime.Now;

    [StringLength(500, ErrorMessage = "500 caractères maximum.")]
    public string? Motif { get; set; }

    [StringLength(2000, ErrorMessage = "2000 caractères maximum.")]
    public string? Diagnostic { get; set; }

    [Display(Name = "Traitement prescrit")]
    [StringLength(2000, ErrorMessage = "2000 caractères maximum.")]
    public string? TraitementPrescrit { get; set; }

    [Display(Name = "Coût total")]
    [Range(0, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    public decimal CoutTotal { get; set; }

    public StatutConsultation Statut { get; set; } = StatutConsultation.Planifiee;

    [Display(Name = "Animal")]
    public int AnimalId { get; set; }
    public Animal? Animal { get; set; }

    [Display(Name = "Vétérinaire")]
    public int VeterinaireId { get; set; }
    public Veterinaire? Veterinaire { get; set; }
}
