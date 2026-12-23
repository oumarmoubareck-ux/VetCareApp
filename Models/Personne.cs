using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace VetCareApp.Models;

public abstract class Personne
{
    public int Id { get; set; }

    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Le nom est obligatoire."), StringLength(80, ErrorMessage = "80 caractères maximum.")]
    public string Nom { get; set; } = string.Empty;

    [Display(Name = "Prénom")]
    [Required(ErrorMessage = "Le prénom est obligatoire."), StringLength(80, ErrorMessage = "80 caractères maximum.")]
    public string Prenom { get; set; } = string.Empty;

    [Display(Name = "Téléphone")]
    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Numéro de téléphone non valide."), StringLength(25, ErrorMessage = "25 caractères maximum.")]
    public string Telephone { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Adresse email non valide."), StringLength(120, ErrorMessage = "120 caractères maximum.")]
    public string Email { get; set; } = string.Empty;

    [NotMapped]
    public string NomComplet => $"{Prenom} {Nom}";
}
