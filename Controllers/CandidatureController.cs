using GestionCandidatures.Data;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

public class CandidatureController : Controller
{
    private readonly ApplicationDbContext _context;

    public CandidatureController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var candidatures = await _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .ToListAsync();
        return View(candidatures);
    }

    public async Task<IActionResult> Details(int id)
    {
        var candidature = await _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (candidature == null) return NotFound();
        return View(candidature);
    }

    public IActionResult Create()
    {
        ViewBag.Candidats = new SelectList(_context.Candidats, "Id", "Nom");
        ViewBag.Offres = new SelectList(_context.Offres, "Id", "Titre");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Candidature candidature)
    {
        if (ModelState.IsValid)
        {
            _context.Candidatures.Add(candidature);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Candidats = new SelectList(_context.Candidats, "Id", "Nom");
        ViewBag.Offres = new SelectList(_context.Offres, "Id", "Titre");
        return View(candidature);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature == null) return NotFound();
        ViewBag.Candidats = new SelectList(_context.Candidats, "Id", "Nom", candidature.CandidatId);
        ViewBag.Offres = new SelectList(_context.Offres, "Id", "Titre", candidature.OffreId);
        return View(candidature);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Candidature candidature)
    {
        if (id != candidature.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Candidatures.Update(candidature);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.Candidats = new SelectList(_context.Candidats, "Id", "Nom");
        ViewBag.Offres = new SelectList(_context.Offres, "Id", "Titre");
        return View(candidature);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var candidature = await _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (candidature == null) return NotFound();
        return View(candidature);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature != null)
        {
            _context.Candidatures.Remove(candidature);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}