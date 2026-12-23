using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Veterinaire : Personne
{
    [Display(Name = "Matricule")]
    [Required(ErrorMessage = "Le matricule est obligatoire."), StringLength(40, ErrorMessage = "40 caractères maximum.")]
    public string Matricule { get; set; } = string.Empty;

    [Display(Name = "Spécialité")]
    [Required(ErrorMessage = "La spécialité est obligatoire."), StringLength(100, ErrorMessage = "100 caractères maximum.")]
    public string Specialite { get; set; } = string.Empty;

    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
}
