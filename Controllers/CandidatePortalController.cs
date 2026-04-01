using System.Security.Claims;
using GestionCandidatures.Data;
using GestionCandidatures.Extensions;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = AppRoles.Candidate)]
public class CandidatePortalController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly PasswordHasher<CandidateAccount> _passwordHasher = new();

    public CandidatePortalController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IActionResult> MonProfil()
    {
        var candidatId = GetCurrentCandidatId();
        if (candidatId == null)
        {
            return Challenge();
        }

        var candidat = await _context.Candidats.FirstOrDefaultAsync(c => c.Id == candidatId);
        if (candidat == null)
        {
            return NotFound();
        }

        return View(MapToProfileViewModel(candidat));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MonProfil(CandidateProfileViewModel model)
    {
        var candidatId = GetCurrentCandidatId();
        if (candidatId == null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            var candidateForView = await _context.Candidats.FirstOrDefaultAsync(c => c.Id == candidatId);
            model.CurrentCvPath = candidateForView?.CV;
            return View(model);
        }

        var candidat = await _context.Candidats.FirstOrDefaultAsync(c => c.Id == candidatId);
        var account = await _context.CandidateAccounts.FirstOrDefaultAsync(a => a.CandidatId == candidatId);

        if (candidat == null || account == null)
        {
            return NotFound();
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        var emailAlreadyUsed = await _context.CandidateAccounts
            .AnyAsync(a => a.Email == normalizedEmail && a.CandidatId != candidatId.Value);

        var adminEmailAlreadyUsed = await _context.AdminAccounts
            .AnyAsync(a => a.Email == normalizedEmail);

        if (emailAlreadyUsed || adminEmailAlreadyUsed)
        {
            ModelState.AddModelError(nameof(model.Email), "Cet email est deja utilise.");
            model.CurrentCvPath = candidat.CV;
            return View(model);
        }

        var oldCvPath = candidat.CV;
        var newCvPath = oldCvPath;

        if (model.CvFile != null && model.CvFile.Length > 0)
        {
            if (!IsPdfFile(model.CvFile))
            {
                ModelState.AddModelError(nameof(model.CvFile), "Le fichier doit etre au format PDF.");
                model.CurrentCvPath = oldCvPath;
                return View(model);
            }

            newCvPath = await SaveCvAsync(model.CvFile);
        }

        candidat.Nom = model.Nom.Trim();
        candidat.Prenom = model.Prenom.Trim();
        candidat.Email = normalizedEmail;
        candidat.Telephone = model.Telephone.Trim();
        candidat.AnneesExperience = model.AnneesExperience;
        candidat.NiveauEtudes = model.NiveauEtudes.Trim();
        candidat.Competences = model.Competences.Trim();
        candidat.LinkedInUrl = model.LinkedInUrl.Trim();
        candidat.PortfolioUrl = model.PortfolioUrl.Trim();
        candidat.CV = newCvPath ?? string.Empty;

        account.Email = normalizedEmail;

        await _context.SaveChangesAsync();

        if (!string.Equals(oldCvPath, newCvPath, StringComparison.OrdinalIgnoreCase))
        {
            DeleteCvIfExists(oldCvPath);
        }

        await SignInCandidateAsync(account, candidat);

        this.SetToastSuccess("Votre profil a ete mis a jour.");
        return RedirectToAction(nameof(MonProfil));
    }

    public async Task<IActionResult> Offres(string? search, int page = 1)
    {
        const int pageSize = 10;
        var candidatId = GetCurrentCandidatId();
        if (candidatId == null)
        {
            return Challenge();
        }

        var query = _context.Offres
            .Where(o => o.Statut == "Ouverte")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o =>
                o.Titre.Contains(term) ||
                o.Description.Contains(term) ||
                o.Localisation.Contains(term));
        }

        var appliedOfferIds = await _context.Candidatures
            .Where(c => c.CandidatId == candidatId)
            .Select(c => c.OffreId)
            .ToListAsync();

        ViewBag.AppliedOfferIds = appliedOfferIds;
        ViewBag.Search = search;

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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Postuler(int offreId)
    {
        var candidatId = GetCurrentCandidatId();
        if (candidatId == null)
        {
            return Challenge();
        }

        var offre = await _context.Offres.FirstOrDefaultAsync(o => o.Id == offreId && o.Statut == "Ouverte");
        if (offre == null)
        {
            this.SetToastWarning("Cette offre n'est pas disponible.");
            return RedirectToAction(nameof(Offres));
        }

        var alreadyApplied = await _context.Candidatures
            .AnyAsync(c => c.CandidatId == candidatId && c.OffreId == offreId);

        if (alreadyApplied)
        {
            this.SetToastWarning("Vous avez deja postule a cette offre.");
            return RedirectToAction(nameof(Offres));
        }

        var candidature = new Candidature
        {
            CandidatId = candidatId.Value,
            OffreId = offreId,
            DateCandidature = DateTime.Now,
            Statut = "En attente"
        };

        _context.Candidatures.Add(candidature);
        await _context.SaveChangesAsync();

        _context.CandidatureHistoriques.Add(new CandidatureHistorique
        {
            CandidatureId = candidature.Id,
            Statut = candidature.Statut,
            DateChangement = DateTime.Now
        });

        await _context.SaveChangesAsync();

        this.SetToastSuccess("Votre candidature a ete envoyee.");
        return RedirectToAction(nameof(MesCandidatures));
    }

    public async Task<IActionResult> MesCandidatures()
    {
        var candidatId = GetCurrentCandidatId();
        if (candidatId == null)
        {
            return Challenge();
        }

        var candidatures = await _context.Candidatures
            .Where(c => c.CandidatId == candidatId)
            .Include(c => c.Offre)
            .OrderByDescending(c => c.DateCandidature)
            .ToListAsync();

        return View(candidatures);
    }

    private int? GetCurrentCandidatId()
    {
        var claimValue = User.FindFirstValue(CandidateClaimTypes.CandidatId);
        return int.TryParse(claimValue, out var id) ? id : null;
    }

    private static CandidateProfileViewModel MapToProfileViewModel(Candidat candidat)
    {
        return new CandidateProfileViewModel
        {
            Id = candidat.Id,
            Nom = candidat.Nom,
            Prenom = candidat.Prenom,
            Email = candidat.Email,
            Telephone = candidat.Telephone,
            AnneesExperience = candidat.AnneesExperience,
            NiveauEtudes = candidat.NiveauEtudes,
            Competences = candidat.Competences,
            LinkedInUrl = candidat.LinkedInUrl,
            PortfolioUrl = candidat.PortfolioUrl,
            CurrentCvPath = candidat.CV
        };
    }

    private async Task SignInCandidateAsync(CandidateAccount account, Candidat candidat)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new(ClaimTypes.Name, $"{candidat.Prenom} {candidat.Nom}".Trim()),
            new(ClaimTypes.Email, account.Email),
            new(ClaimTypes.Role, AppRoles.Candidate),
            new(CandidateClaimTypes.CandidatId, candidat.Id.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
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
        return Path.GetExtension(file.FileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
               || string.Equals(file.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase);
    }

    private static void DeleteCvIfExists(string? cvPath)
    {
        if (string.IsNullOrWhiteSpace(cvPath))
        {
            return;
        }

        var relativePath = cvPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath);

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
