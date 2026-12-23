# VetCareApp – TP Programmation Web I (.NET 8)

Application de gestion d'un cabinet vétérinaire réalisée avec ASP.NET Core MVC, Entity Framework Core Code First, SQL Server et Bootstrap 5.

## 1. Prérequis
- Visual Studio 2022 avec la charge de travail **ASP.NET et développement web**
- .NET 8 SDK
- SQL Server LocalDB (installé avec Visual Studio) ou SQL Server
- Extension / outils Entity Framework Core

## 2. Ouvrir le projet
Ouvrir `VetCareApp.csproj` dans Visual Studio, puis restaurer les packages NuGet.

## 3. Vérifier la connexion SQL Server
Dans `appsettings.json`, la connexion par défaut est :
`(localdb)\\MSSQLLocalDB`, base `VetCareDb`.
Si vous utilisez une autre instance SQL Server, remplacez la valeur `Server=...`.

## 4. Créer la base de données
Dans **Tools > NuGet Package Manager > Package Manager Console**, exécuter :
```powershell
Update-Database
```
Ou avec le terminal à la racine du projet :
```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
```
Le programme appelle aussi `Database.Migrate()` au démarrage. La migration initiale est déjà dans `Migrations/` : ne pas relancer `Add-Migration InitialCreate`. Cette étape est donc facultative.

## 5. Lancer
Appuyer sur F5. Le `DbInitializer` ajoute automatiquement des données de démonstration si la base est vide : 2 propriétaires, 2 vétérinaires, 3 animaux et 3 consultations.

## 6. Fonctionnalités incluses
- Tableau de bord : totaux des propriétaires, vétérinaires, animaux et chiffre d'affaires mensuel des consultations terminées.
- Propriétaires : création, liste, recherche, détails, modification, suppression protégée par Restrict.
- Vétérinaires : CRUD, recherche, matricule unique, agenda via leurs consultations.
- Animaux : CRUD, recherche par nom / numéro de puce, filtre par espèce, âge calculé, historique de consultations.
- Consultations : filtre par statut, fiche détaillée, planification (date à venir, créneau du vétérinaire libre), clôture avec diagnostic / traitement / coût, annulation uniquement à l'état Planifiee.
- Relations configurées en `Restrict` pour préserver l'historique médical.

## 7. Interface
- Styles : `wwwroot/css/site.css` (couleurs regroupées en haut du fichier).
- JavaScript : `wwwroot/js/site.js` (confirmation d'annulation, protection contre le double envoi).
- Libellés et symboles communs : `Helpers/Affichage.cs`.
- Bootstrap et Bootstrap Icons sont chargés depuis un CDN : une connexion Internet est nécessaire.

## 8. Remarques importantes pour le TP
- L'héritage `Personne` utilise TPC : `Proprietaire` et `Veterinaire` sont stockés dans deux tables distinctes.
- Les statuts du modèle sont `Planifiee`, `Terminee`, `Annulee`.
- Une consultation terminée ou annulée n'est plus modifiable via le workflow prévu.
- Le projet est un socle complet de départ pour le TP. Vérifier et ajuster les vues selon les consignes exactes de votre enseignant et votre instance SQL Server.
