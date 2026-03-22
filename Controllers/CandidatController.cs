using GestionCandidatures.Data;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

public class CandidatController : Controller
{
    private readonly ApplicationDbContext _context;

    public CandidatController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Liste
    public async Task<IActionResult> Index()
    {
        var candidats = await _context.Candidats.ToListAsync();
        return View(candidats);
    }

    // Détail
    public async Task<IActionResult> Details(int id)
    {
        var candidat = await _context.Candidats
            .Include(c => c.Candidatures)
            .ThenInclude(c => c.Offre)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (candidat == null) return NotFound();
        return View(candidat);
    }

    // Créer - GET
    public IActionResult Create()
    {
        return View();
    }

    // Créer - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Candidat candidat)
    {
        if (ModelState.IsValid)
        {
            _context.Candidats.Add(candidat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(candidat);
    }

    // Modifier - GET
    public async Task<IActionResult> Edit(int id)
    {
        var candidat = await _context.Candidats.FindAsync(id);
        if (candidat == null) return NotFound();
        return View(candidat);
    }

    // Modifier - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Candidat candidat)
    {
        if (id != candidat.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Candidats.Update(candidat);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(candidat);
    }

    // Supprimer - GET
    public async Task<IActionResult> Delete(int id)
    {
        var candidat = await _context.Candidats.FindAsync(id);
        if (candidat == null) return NotFound();
        return View(candidat);
    }

    // Supprimer - POST
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var candidat = await _context.Candidats.FindAsync(id);
        if (candidat != null)
        {
            _context.Candidats.Remove(candidat);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}