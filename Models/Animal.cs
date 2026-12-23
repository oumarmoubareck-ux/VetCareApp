using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetCareApp.Models;

public class Animal
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(80, ErrorMessage = "80 caractères maximum.")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Espèce")]
    [Required(ErrorMessage = "L'espèce est obligatoire."), StringLength(40, ErrorMessage = "40 caractères maximum.")]
    public string Espece { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "80 caractères maximum.")]
    public string? Race { get; set; }

    [Display(Name = "Date de naissance")]
    [DataType(DataType.Date)]
    public DateTime DateNaissance { get; set; } = DateTime.Today;

    [Display(Name = "Poids (kg)")]
    [Range(0.01, 500, ErrorMessage = "Le poids doit être compris entre 0.01 et 500 kg.")]
    public decimal Poids { get; set; }

    [Display(Name = "Numéro de puce")]
    [StringLength(60, ErrorMessage = "60 caractères maximum.")]
    public string? NumeroPuce { get; set; }

    [Display(Name = "Propriétaire")]
    [ForeignKey(nameof(Proprietaire))]
    public int ProprietaireId { get; set; }
    public Proprietaire? Proprietaire { get; set; }

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();

    [NotMapped]
    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - DateNaissance.Year;
            if (DateNaissance.Date > today.AddYears(-age)) age--;
            return Math.Max(0, age);
        }
    }

    /// <summary>Âge lisible : en mois avant un an, en années ensuite.</summary>
    [NotMapped]
    public string AgeTexte
    {
        get
        {
            if (Age >= 1) return Age == 1 ? "1 an" : $"{Age} ans";
            var today = DateTime.Today;
            var mois = (today.Year - DateNaissance.Year) * 12 + today.Month - DateNaissance.Month;
            if (DateNaissance.Day > today.Day) mois--;
            return mois < 1 ? "Moins d'un mois" : $"{mois} mois";
        }
    }
}
