using GestionCandidatures.Data;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

public class OffreController : Controller
{
    private readonly ApplicationDbContext _context;

    public OffreController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var offres = await _context.Offres.ToListAsync();
        return View(offres);
    }

    public async Task<IActionResult> Details(int id)
    {
        var offre = await _context.Offres
            .Include(o => o.Candidatures)
            .ThenInclude(c => c.Candidat)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (offre == null) return NotFound();
        return View(offre);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Offre offre)
    {
        if (ModelState.IsValid)
        {
            _context.Offres.Add(offre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(offre);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var offre = await _context.Offres.FindAsync(id);
        if (offre == null) return NotFound();
        return View(offre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Offre offre)
    {
        if (id != offre.Id) return NotFound();
        if (ModelState.IsValid)
        {
            _context.Offres.Update(offre);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(offre);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var offre = await _context.Offres.FindAsync(id);
        if (offre == null) return NotFound();
        return View(offre);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var offre = await _context.Offres.FindAsync(id);
        if (offre != null)
        {
            _context.Offres.Remove(offre);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}