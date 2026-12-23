using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class AnimauxController : Controller
{
    private const string ErreurEnregistrement = "Enregistrement impossible. Vérifiez les informations puis réessayez.";

    private readonly VetCareDbContext _db;
    public AnimauxController(VetCareDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? recherche, string? espece)
    {
        var query = _db.Animaux.Include(a => a.Proprietaire).AsQueryable();
        if (!string.IsNullOrWhiteSpace(recherche))
            query = query.Where(a => a.Nom.Contains(recherche) || (a.NumeroPuce != null && a.NumeroPuce.Contains(recherche)));
        if (!string.IsNullOrWhiteSpace(espece)) query = query.Where(a => a.Espece == espece);
        ViewBag.Recherche = recherche;
        ViewBag.Espece = espece;
        ViewBag.Especes = new SelectList(await _db.Animaux.Select(a => a.Espece).Distinct().OrderBy(e => e).ToListAsync(), espece);
        return View(await query.OrderBy(a => a.Nom).ToListAsync());
    }

    private async Task ChargerProprietaires(int? selected = null) =>
        ViewBag.ProprietaireId = new SelectList(await _db.Proprietaires.OrderBy(p => p.Nom)
            .Select(p => new { p.Id, NomComplet = p.Prenom + " " + p.Nom }).ToListAsync(), "Id", "NomComplet", selected);

    private async Task ValiderAsync(Animal model)
    {
        if (model.DateNaissance.Date > DateTime.Today)
            ModelState.AddModelError(nameof(model.DateNaissance), "La date de naissance ne peut pas être dans le futur.");
        if (model.NumeroPuce != null && await _db.Animaux.AnyAsync(a => a.NumeroPuce == model.NumeroPuce && a.Id != model.Id))
            ModelState.AddModelError(nameof(model.NumeroPuce), "Numéro de puce déjà utilisé.");
        if (model.ProprietaireId != 0 && !await _db.Proprietaires.AnyAsync(p => p.Id == model.ProprietaireId))
            ModelState.AddModelError(nameof(model.ProprietaireId), "Propriétaire introuvable.");
    }

    public async Task<IActionResult> Create() { await ChargerProprietaires(); return View(new Animal()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")] Animal model)
    {
        await ValiderAsync(model);
        if (!ModelState.IsValid) { await ChargerProprietaires(model.ProprietaireId); return View(model); }
        _db.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", ErreurEnregistrement); await ChargerProprietaires(model.ProprietaireId); return View(model); }
        TempData["Success"] = $"{model.Nom} a été enregistré.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Animaux.Include(a => a.Proprietaire)
            .Include(a => a.Consultations).ThenInclude(c => c.Veterinaire)
            .FirstOrDefaultAsync(a => a.Id == id);
        return item == null ? NotFound() : View(item);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Animaux.FindAsync(id);
        if (item == null) return NotFound();
        await ChargerProprietaires(item.ProprietaireId); return View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Espece,Race,DateNaissance,Poids,NumeroPuce,ProprietaireId")] Animal model)
    {
        if (id != model.Id || !await _db.Animaux.AnyAsync(a => a.Id == id)) return NotFound();
        await ValiderAsync(model);
        if (!ModelState.IsValid) { await ChargerProprietaires(model.ProprietaireId); return View(model); }
        _db.Update(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", ErreurEnregistrement); await ChargerProprietaires(model.ProprietaireId); return View(model); }
        TempData["Success"] = $"{model.Nom} a été enregistré.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Animaux.Include(a => a.Proprietaire).FirstOrDefaultAsync(a => a.Id == id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Animaux.FindAsync(id);
        if (item == null) return NotFound();
        try { _db.Remove(item); await _db.SaveChangesAsync(); TempData["Success"] = $"{item.Nom} a été supprimé."; }
        catch (DbUpdateException) { TempData["Error"] = "Suppression impossible : cet animal possède un historique médical."; }
        return RedirectToAction(nameof(Index));
    }
}
