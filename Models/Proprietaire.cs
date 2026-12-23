using System.ComponentModel.DataAnnotations;

namespace VetCareApp.Models;

public class Proprietaire : Personne
{
    [Display(Name = "Adresse postale")]
    [Required(ErrorMessage = "L'adresse est obligatoire."), StringLength(180, ErrorMessage = "180 caractères maximum.")]
    public string AdressePostale { get; set; } = string.Empty;

    [Display(Name = "Date d'inscription")]
    [DataType(DataType.Date)]
    public DateTime DateInscription { get; set; } = DateTime.Today;

    public ICollection<Animal> Animaux { get; set; } = new List<Animal>();
}
