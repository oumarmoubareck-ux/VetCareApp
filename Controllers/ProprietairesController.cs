using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class ProprietairesController : Controller
{
    private readonly VetCareDbContext _db;
    public ProprietairesController(VetCareDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? recherche)
    {
        var query = _db.Proprietaires.Include(p => p.Animaux).AsQueryable();
        if (!string.IsNullOrWhiteSpace(recherche))
            query = query.Where(p => p.Nom.Contains(recherche) || p.Prenom.Contains(recherche)
                || p.Telephone.Contains(recherche) || p.Email.Contains(recherche));
        ViewBag.Recherche = recherche;
        return View(await query.OrderBy(p => p.Nom).ToListAsync());
    }

    public IActionResult Create() => View(new Proprietaire());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,Email,AdressePostale,DateInscription")] Proprietaire model)
    {
        if (!ModelState.IsValid) return View(model);
        _db.Add(model); await _db.SaveChangesAsync();
        TempData["Success"] = $"{model.NomComplet} a été ajouté aux propriétaires.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await _db.Proprietaires.Include(p => p.Animaux)
            .ThenInclude(a => a.Consultations).FirstOrDefaultAsync(p => p.Id == id);
        return item == null ? NotFound() : View(item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Proprietaires.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,Email,AdressePostale,DateInscription")] Proprietaire model)
    {
        if (id != model.Id || !await _db.Proprietaires.AnyAsync(p => p.Id == id)) return NotFound();
        if (!ModelState.IsValid) return View(model);
        _db.Update(model); await _db.SaveChangesAsync();
        TempData["Success"] = $"La fiche de {model.NomComplet} a été mise à jour.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Proprietaires.FindAsync(id);
        return item == null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item = await _db.Proprietaires.FindAsync(id);
        if (item == null) return NotFound();
        try { _db.Remove(item); await _db.SaveChangesAsync(); TempData["Success"] = $"La fiche de {item.NomComplet} a été supprimée."; }
        catch (DbUpdateException) { TempData["Error"] = "Suppression impossible : ce propriétaire possède encore des animaux."; }
        return RedirectToAction(nameof(Index));
    }
}
