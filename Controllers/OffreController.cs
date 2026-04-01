using GestionCandidatures.Data;
using GestionCandidatures.Extensions;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class OffreController : Controller
{
    private readonly ApplicationDbContext _context;

    public OffreController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? statut, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.Offres.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o =>
                o.Titre.Contains(term) ||
                o.Description.Contains(term) ||
                o.Localisation.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(o => o.Statut == statut);
        }

        ViewBag.Search = search;
        ViewBag.Statut = statut;
        ViewBag.Statuts = await _context.Offres
            .Select(o => o.Statut)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var offres = await query
            .OrderByDescending(o => o.DatePublication)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new PagedListViewModel<Offre>
        {
            Items = offres,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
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
            this.SetToastSuccess("Offre creee avec succes.");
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
            this.SetToastSuccess("Offre modifiee avec succes.");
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
            this.SetToastSuccess("Offre supprimee avec succes.");
        }
        else
        {
            this.SetToastWarning("Offre introuvable.");
        }
        return RedirectToAction(nameof(Index));
    }
}