using GestionCandidatures.Data;
using GestionCandidatures.Extensions;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace GestionCandidatures.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class CandidatureController : Controller
{
    private readonly ApplicationDbContext _context;

    public CandidatureController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? search, string? statut, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                (c.Candidat != null && (
                    c.Candidat.Nom.Contains(term) ||
                    c.Candidat.Prenom.Contains(term) ||
                    c.Candidat.Email.Contains(term))) ||
                (c.Offre != null && c.Offre.Titre.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(c => c.Statut == statut);
        }

        ViewBag.Search = search;
        ViewBag.Statut = statut;
        ViewBag.Statuts = await _context.Candidatures
            .Select(c => c.Statut)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var candidatures = await query
            .OrderByDescending(c => c.DateCandidature)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new PagedListViewModel<Candidature>
        {
            Items = candidatures,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var candidature = await _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .Include(c => c.Historiques)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (candidature == null) return NotFound();

        candidature.Historiques = candidature.Historiques
            .OrderByDescending(h => h.DateChangement)
            .ToList();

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

            _context.CandidatureHistoriques.Add(new CandidatureHistorique
            {
                CandidatureId = candidature.Id,
                Statut = candidature.Statut,
                DateChangement = DateTime.Now
            });
            await _context.SaveChangesAsync();

            this.SetToastSuccess("Candidature creee avec succes.");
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

        var existingCandidature = await _context.Candidatures.FindAsync(id);
        if (existingCandidature == null) return NotFound();

        if (ModelState.IsValid)
        {
            var oldStatut = existingCandidature.Statut;

            existingCandidature.CandidatId = candidature.CandidatId;
            existingCandidature.OffreId = candidature.OffreId;
            existingCandidature.DateCandidature = candidature.DateCandidature;
            existingCandidature.Statut = candidature.Statut;

            await _context.SaveChangesAsync();

            if (!string.Equals(oldStatut, candidature.Statut, StringComparison.OrdinalIgnoreCase))
            {
                _context.CandidatureHistoriques.Add(new CandidatureHistorique
                {
                    CandidatureId = existingCandidature.Id,
                    Statut = candidature.Statut,
                    DateChangement = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }

            this.SetToastSuccess("Candidature modifiee avec succes.");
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
            var historiques = await _context.CandidatureHistoriques
                .Where(h => h.CandidatureId == id)
                .ToListAsync();

            if (historiques.Count > 0)
            {
                _context.CandidatureHistoriques.RemoveRange(historiques);
            }

            _context.Candidatures.Remove(candidature);
            await _context.SaveChangesAsync();
            this.SetToastSuccess("Candidature supprimee avec succes.");
        }
        else
        {
            this.SetToastWarning("Candidature introuvable.");
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatut(int id, string newStatut)
    {
        var candidature = await _context.Candidatures.FindAsync(id);
        if (candidature == null)
        {
            return Json(new { success = false, message = "Candidature introuvable." });
        }

        var oldStatut = candidature.Statut;
        candidature.Statut = newStatut;
        await _context.SaveChangesAsync();

        // Créer l'historique si le statut a changé
        if (!string.Equals(oldStatut, newStatut, StringComparison.OrdinalIgnoreCase))
        {
            _context.CandidatureHistoriques.Add(new CandidatureHistorique
            {
                CandidatureId = id,
                Statut = newStatut,
                DateChangement = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }

        return Json(new { success = true, message = "Statut mis à jour avec succès.", newStatut });
    }

    public async Task<IActionResult> ExportCsv(string? search, string? statut)
    {
        var query = _context.Candidatures
            .Include(c => c.Candidat)
            .Include(c => c.Offre)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                (c.Candidat != null && (
                    c.Candidat.Nom.Contains(term) ||
                    c.Candidat.Prenom.Contains(term) ||
                    c.Candidat.Email.Contains(term))) ||
                (c.Offre != null && c.Offre.Titre.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(statut))
        {
            query = query.Where(c => c.Statut == statut);
        }

        var rows = await query
            .OrderByDescending(c => c.DateCandidature)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Candidat,Email,Offre,DateCandidature,Statut");

        foreach (var row in rows)
        {
            var candidat = $"{row.Candidat?.Prenom} {row.Candidat?.Nom}".Trim();
            sb.AppendLine(string.Join(",",
                EscapeCsv(candidat),
                EscapeCsv(row.Candidat?.Email ?? string.Empty),
                EscapeCsv(row.Offre?.Titre ?? string.Empty),
                EscapeCsv(row.DateCandidature.ToString("yyyy-MM-dd")),
                EscapeCsv(row.Statut)));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        var fileName = $"candidatures-{DateTime.Now:yyyyMMdd-HHmm}.csv";
        return File(bytes, "text/csv", fileName);
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}