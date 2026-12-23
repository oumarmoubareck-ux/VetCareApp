using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ConsultationsController : Controller
{
    private readonly VetCareDbContext _db;
    public ConsultationsController(VetCareDbContext db) => _db = db;

    private async Task ChargerListes(int? animalId = null, int? veterinaireId = null)
    {
        ViewBag.AnimalId = new SelectList(await _db.Animaux.OrderBy(a => a.Nom)
            .Select(a => new { a.Id, Libelle = a.Nom + " – " + a.Proprietaire!.Prenom + " " + a.Proprietaire.Nom })
            .ToListAsync(), "Id", "Libelle", animalId);
        ViewBag.VeterinaireId = new SelectList(await _db.Veterinaires.OrderBy(v => v.Nom)
            .Select(v => new { v.Id, NomComplet = v.Prenom + " " + v.Nom }).ToListAsync(), "Id", "NomComplet", veterinaireId);
    }

    private Task<Consultation?> ChargerAsync(int id) =>
        _db.Consultations
            .Include(c => c.Animal).ThenInclude(a => a!.Proprietaire)
            .Include(c => c.Veterinaire)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IActionResult> Index(StatutConsultation? statut)
    {
        var query = _db.Consultations.Include(c => c.Animal).Include(c => c.Veterinaire).AsQueryable();
        if (statut != null) query = query.Where(c => c.Statut == statut);
        ViewBag.Statut = statut;
        return View(await query.OrderByDescending(c => c.DateHeure).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await ChargerAsync(id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Create(int? animalId)
    {
        await ChargerListes(animalId);
        // Prochaine heure pleine, sans secondes : plus simple à ajuster dans le formulaire.
        var maintenant = DateTime.Now;
        return View(new Consultation
        {
            DateHeure = maintenant.Date.AddHours(maintenant.Hour + 1),
            AnimalId = animalId ?? 0
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateHeure,Motif,AnimalId,VeterinaireId")] Consultation model)
    {
        if (ModelState.IsValid)
        {
            if (model.DateHeure < DateTime.Now)
                ModelState.AddModelError(nameof(model.DateHeure), "Choisissez une date à venir.");
            else if (await _db.Consultations.AnyAsync(c => c.VeterinaireId == model.VeterinaireId
                         && c.DateHeure == model.DateHeure && c.Statut == StatutConsultation.Planifiee))
                ModelState.AddModelError(nameof(model.DateHeure), "Ce vétérinaire a déjà une consultation à cette heure.");
            if (!await _db.Animaux.AnyAsync(a => a.Id == model.AnimalId))
                ModelState.AddModelError(nameof(model.AnimalId), "Animal introuvable.");
            if (!await _db.Veterinaires.AnyAsync(v => v.Id == model.VeterinaireId))
                ModelState.AddModelError(nameof(model.VeterinaireId), "Vétérinaire introuvable.");
        }
        if (!ModelState.IsValid) { await ChargerListes(model.AnimalId, model.VeterinaireId); return View(model); }

        model.Statut = StatutConsultation.Planifiee;
        model.CoutTotal = 0;
        _db.Add(model); await _db.SaveChangesAsync();
        TempData["Success"] = $"Consultation planifiée le {model.DateHeure:dd/MM/yyyy à HH:mm}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Cloturer(int id)
    {
        var item = await ChargerAsync(id);
        if (item == null) return NotFound();
        if (item.Statut != StatutConsultation.Planifiee) return DejaTraitee("clôturée");
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cloturer(int id, string? diagnostic, string? traitementPrescrit, decimal? coutTotal)
    {
        var item = await ChargerAsync(id);
        if (item == null) return NotFound();
        if (item.Statut != StatutConsultation.Planifiee) return DejaTraitee("clôturée");

        ValiderTexte(nameof(item.Diagnostic), diagnostic, "Le diagnostic est obligatoire.");
        ValiderTexte(nameof(item.TraitementPrescrit), traitementPrescrit, "Le traitement est obligatoire.");
        if (coutTotal is null or <= 0 or > 100000)
            ModelState.AddModelError(nameof(item.CoutTotal), "Le coût doit être compris entre 0.01 et 100000.");

        // Affecté avant le contrôle pour réafficher la saisie en cas d'erreur (rien n'est encore enregistré).
        item.Diagnostic = diagnostic;
        item.TraitementPrescrit = traitementPrescrit;
        item.CoutTotal = coutTotal ?? 0;
        if (!ModelState.IsValid) return View(item);

        item.Statut = StatutConsultation.Terminee;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Consultation clôturée et facturée.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        var item = await _db.Consultations.FindAsync(id);
        if (item == null) return NotFound();
        if (item.Statut != StatutConsultation.Planifiee) return DejaTraitee("annulée");
        item.Statut = StatutConsultation.Annulee;
        await _db.SaveChangesAsync();
        TempData["Success"] = "Consultation annulée.";
        return RedirectToAction(nameof(Index));
    }

    private void ValiderTexte(string champ, string? valeur, string messageVide)
    {
        if (string.IsNullOrWhiteSpace(valeur)) ModelState.AddModelError(champ, messageVide);
        else if (valeur.Length > 2000) ModelState.AddModelError(champ, "2000 caractères maximum.");
    }

    private IActionResult DejaTraitee(string action)
    {
        TempData["Error"] = $"Seule une consultation planifiée peut être {action}.";
        return RedirectToAction(nameof(Index));
    }
}
