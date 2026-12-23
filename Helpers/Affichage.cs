using VetCareApp.Models;

namespace VetCareApp.Helpers;

/// <summary>Libellés et symboles partagés par les vues.</summary>
public static class Affichage
{
    public static string Libelle(StatutConsultation statut) => statut switch
    {
        StatutConsultation.Planifiee => "Planifiée",
        StatutConsultation.Terminee => "Terminée",
        StatutConsultation.Annulee => "Annulée",
        _ => statut.ToString()
    };

    public static string ClasseStatut(StatutConsultation statut) => statut switch
    {
        StatutConsultation.Planifiee => "statut-planifiee",
        StatutConsultation.Terminee => "statut-terminee",
        _ => "statut-annulee"
    };

    public static string Emoji(string? espece) => espece switch
    {
        "Chien" => "🐶",
        "Chat" => "🐱",
        "Oiseau" => "🦜",
        "Lapin" => "🐰",
        _ => "🐾"
    };

    public static string Initiales(Personne personne) =>
        (Premiere(personne.Prenom) + Premiere(personne.Nom)).ToUpperInvariant();

    private static string Premiere(string? texte) =>
        string.IsNullOrEmpty(texte) ? "" : texte.Substring(0, 1);
}
