using GestionCandidatures.Data;
using GestionCandidatures.Extensions;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class CandidatController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CandidatController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    // Liste
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 10;
        var query = _context.Candidats.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(c =>
                c.Nom.Contains(term) ||
                c.Prenom.Contains(term) ||
                c.Email.Contains(term) ||
                c.Telephone.Contains(term) ||
                c.Competences.Contains(term) ||
                c.NiveauEtudes.Contains(term));
        }

        ViewBag.Search = search;

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        var candidats = await query
            .OrderBy(c => c.Nom)
            .ThenBy(c => c.Prenom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new PagedListViewModel<Candidat>
        {
            Items = candidats,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return View(model);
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
    public async Task<IActionResult> Create(Candidat candidat, IFormFile? cvFile)
    {
        if (cvFile == null || cvFile.Length == 0)
        {
            ModelState.AddModelError("CV", "Le CV au format PDF est obligatoire.");
        }
        else if (!IsPdfFile(cvFile))
        {
            ModelState.AddModelError("CV", "Le fichier doit etre au format PDF.");
        }

        if (ModelState.IsValid)
        {
            candidat.CV = await SaveCvAsync(cvFile!);
            _context.Candidats.Add(candidat);
            await _context.SaveChangesAsync();
            this.SetToastSuccess("Candidat cree avec succes.");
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
    public async Task<IActionResult> Edit(int id, Candidat candidat, IFormFile? cvFile)
    {
        if (id != candidat.Id) return NotFound();

        var existingCandidat = await _context.Candidats.FindAsync(id);
        if (existingCandidat == null) return NotFound();

        if (ModelState.IsValid)
        {
            existingCandidat.Nom = candidat.Nom;
            existingCandidat.Prenom = candidat.Prenom;
            existingCandidat.Email = candidat.Email;
            existingCandidat.Telephone = candidat.Telephone;
            existingCandidat.Competences = candidat.Competences;
            existingCandidat.AnneesExperience = candidat.AnneesExperience;
            existingCandidat.NiveauEtudes = candidat.NiveauEtudes;
            existingCandidat.LinkedInUrl = candidat.LinkedInUrl;
            existingCandidat.PortfolioUrl = candidat.PortfolioUrl;

            if (cvFile != null && cvFile.Length > 0)
            {
                if (!IsPdfFile(cvFile))
                {
                    ModelState.AddModelError("CV", "Le fichier doit etre au format PDF.");
                    candidat.CV = existingCandidat.CV;
                    return View(candidat);
                }

                DeleteCvIfExists(existingCandidat.CV);
                existingCandidat.CV = await SaveCvAsync(cvFile);
            }

            await _context.SaveChangesAsync();
            this.SetToastSuccess("Candidat modifie avec succes.");
            return RedirectToAction(nameof(Index));
        }

        candidat.CV = existingCandidat.CV;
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
            DeleteCvIfExists(candidat.CV);
            _context.Candidats.Remove(candidat);
            await _context.SaveChangesAsync();
            this.SetToastSuccess("Candidat supprime avec succes.");
        }
        else
        {
            this.SetToastWarning("Candidat introuvable.");
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveCvAsync(IFormFile cvFile)
    {
        var uploadsDirectory = Path.Combine(_environment.WebRootPath, "uploads", "cv");
        Directory.CreateDirectory(uploadsDirectory);

        var fileName = $"{Guid.NewGuid()}.pdf";
        var filePath = Path.Combine(uploadsDirectory, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await cvFile.CopyToAsync(stream);

        return $"/uploads/cv/{fileName}";
    }

    private static bool IsPdfFile(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName);
        return string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase);
    }

    private void DeleteCvIfExists(string? cvPath)
    {
        if (string.IsNullOrWhiteSpace(cvPath) || !cvPath.StartsWith('/'))
        {
            return;
        }

        var relativePath = cvPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}