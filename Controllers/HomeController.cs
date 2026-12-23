using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetCareApp.Data;
using VetCareApp.Models;

namespace VetCareApp.Controllers;

public class HomeController : Controller
{
    private readonly VetCareDbContext _db;
    public HomeController(VetCareDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalProprietaires = await _db.Proprietaires.CountAsync();
        ViewBag.TotalVeterinaires = await _db.Veterinaires.CountAsync();
        ViewBag.TotalAnimaux = await _db.Animaux.CountAsync();

        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var debutMois = new DateTime(today.Year, today.Month, 1);
        var moisSuivant = debutMois.AddMonths(1);

        ViewBag.RevenuMois = await _db.Consultations
            .Where(c => c.Statut == StatutConsultation.Terminee &&
                        c.DateHeure >= debutMois && c.DateHeure < moisSuivant)
            .SumAsync(c => (decimal?)c.CoutTotal) ?? 0m;

        ViewBag.Prochaines = await _db.Consultations
            .Include(c => c.Animal)
            .Include(c => c.Veterinaire)
            .Where(c => c.Statut == StatutConsultation.Planifiee && c.DateHeure >= tomorrow)
            .OrderBy(c => c.DateHeure).Take(5).ToListAsync();

        var consultations = await _db.Consultations
            .Include(c => c.Animal).ThenInclude(a => a!.Proprietaire)
            .Include(c => c.Veterinaire)
            .Where(c => c.DateHeure >= today && c.DateHeure < tomorrow)
            .OrderBy(c => c.DateHeure).ToListAsync();
        return View(consultations);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? code)
    {
        ViewBag.Code = code;
        return View();
    }
}
