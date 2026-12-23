using Microsoft.EntityFrameworkCore;
using VetCareApp.Models;

namespace VetCareApp.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(VetCareDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Veterinaires.AnyAsync()) return;

        var proprietaire1 = new Proprietaire {
            Nom = "Diallo", Prenom = "Ahmed", Telephone = "221000001",
            Email = "ahmed@example.com", AdressePostale = "Nouakchott",
            DateInscription = DateTime.Today.AddMonths(-4)
        };
        var proprietaire2 = new Proprietaire {
            Nom = "Sow", Prenom = "Fatima", Telephone = "221000002",
            Email = "fatima@example.com", AdressePostale = "Nouakchott",
            DateInscription = DateTime.Today.AddMonths(-2)
        };
        var vet1 = new Veterinaire {
            Nom = "Ba", Prenom = "Mohamed", Telephone = "221000010",
            Email = "m.ba@vetcare.local", Matricule = "VET001", Specialite = "Chirurgie"
        };
        var vet2 = new Veterinaire {
            Nom = "Mint", Prenom = "Aicha", Telephone = "221000011",
            Email = "a.mint@vetcare.local", Matricule = "VET002", Specialite = "Dermatologie"
        };

        db.AddRange(proprietaire1, proprietaire2, vet1, vet2);
        await db.SaveChangesAsync();

        var animals = new[]
        {
            new Animal { Nom = "Max", Espece = "Chien", Race = "Berger", DateNaissance = DateTime.Today.AddYears(-3), Poids = 18, ProprietaireId = proprietaire1.Id, NumeroPuce = "PUCE001" },
            new Animal { Nom = "Mimi", Espece = "Chat", Race = "Siamois", DateNaissance = DateTime.Today.AddYears(-2), Poids = 4, ProprietaireId = proprietaire1.Id, NumeroPuce = "PUCE002" },
            new Animal { Nom = "Coco", Espece = "Oiseau", Race = "Perroquet", DateNaissance = DateTime.Today.AddYears(-1), Poids = 0.8m, ProprietaireId = proprietaire2.Id }
        };
        db.Animaux.AddRange(animals);
        await db.SaveChangesAsync();

        db.Consultations.AddRange(
            new Consultation { AnimalId = animals[0].Id, VeterinaireId = vet1.Id, DateHeure = DateTime.Today.AddDays(1).AddHours(10), Motif = "Contrôle général", Statut = StatutConsultation.Planifiee },
            new Consultation { AnimalId = animals[1].Id, VeterinaireId = vet2.Id, DateHeure = DateTime.Today.AddDays(-2).AddHours(11), Motif = "Problème de peau", Diagnostic = "Dermatite légère", TraitementPrescrit = "Crème adaptée", CoutTotal = 500, Statut = StatutConsultation.Terminee },
            new Consultation { AnimalId = animals[2].Id, VeterinaireId = vet1.Id, DateHeure = DateTime.Today.AddDays(2).AddHours(9), Motif = "Vaccination", Statut = StatutConsultation.Planifiee }
        );
        await db.SaveChangesAsync();
    }
}
