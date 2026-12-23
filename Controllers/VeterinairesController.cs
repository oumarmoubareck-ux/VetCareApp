using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class VeterinairesController : Controller
{
    private const string ErreurEnregistrement = "Enregistrement impossible. Vérifiez les informations puis réessayez.";

    private readonly VetCareDbContext _db;
    public VeterinairesController(VetCareDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? recherche)
    {
        var query = _db.Veterinaires.AsQueryable();
        if (!string.IsNullOrWhiteSpace(recherche))
            query = query.Where(v => v.Nom.Contains(recherche) || v.Prenom.Contains(recherche)
                || v.Matricule.Contains(recherche) || v.Specialite.Contains(recherche));
        ViewBag.Recherche = recherche;
        return View(await query.OrderBy(v => v.Nom).ToListAsync());
    }

    private async Task ValiderAsync(Veterinaire model)
    {
        if (await _db.Veterinaires.AnyAsync(v => v.Matricule == model.Matricule && v.Id != model.Id))
            ModelState.AddModelError(nameof(model.Matricule), "Ce matricule existe déjà.");
    }

    public IActionResult Create() => View(new Veterinaire());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,Email,Matricule,Specialite")] Veterinaire model)
    {
        await ValiderAsync(model);
        if (!ModelState.IsValid) return View(model);
        _db.Add(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", ErreurEnregistrement); return View(model); }
        TempData["Success"] = $"{model.NomComplet} a été ajouté à l'équipe.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Veterinaires.Include(v => v.Consultations)
            .ThenInclude(c => c.Animal).FirstOrDefaultAsync(v => v.Id == id);
        return item == null ? NotFound() : View(item);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Veterinaires.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,Email,Matricule,Specialite")] Veterinaire model)
    {
        if (id != model.Id || !await _db.Veterinaires.AnyAsync(v => v.Id == id)) return NotFound();
        await ValiderAsync(model);
        if (!ModelState.IsValid) return View(model);
        _db.Update(model);
        try { await _db.SaveChangesAsync(); }
        catch (DbUpdateException) { ModelState.AddModelError("", ErreurEnregistrement); return View(model); }
        TempData["Success"] = $"La fiche de {model.NomComplet} a été mise à jour.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Veterinaires.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Veterinaires.FindAsync(id);
        if (item == null) return NotFound();
        try { _db.Remove(item); await _db.SaveChangesAsync(); TempData["Success"] = $"La fiche de {item.NomComplet} a été supprimée."; }
        catch (DbUpdateException) { TempData["Error"] = "Suppression impossible : ce vétérinaire possède des consultations."; }
        return RedirectToAction(nameof(Index));
    }
}
