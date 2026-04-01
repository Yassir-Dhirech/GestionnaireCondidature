using System.Security.Claims;
using GestionCandidatures.Data;
using GestionCandidatures.Extensions;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionCandidatures.Controllers;

public class AuthController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<AdminAccount> _adminPasswordHasher = new();
    private readonly PasswordHasher<CandidateAccount> _candidatePasswordHasher = new();

    public AuthController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(RedirectByRole));
        }

        ViewBag.ReturnUrl = returnUrl;
        return View(new AuthLoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Login(AuthLoginViewModel model, string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();

        var admin = await _context.AdminAccounts.FirstOrDefaultAsync(a => a.Email == normalizedEmail);
        if (admin != null)
        {
            var adminPasswordCheck = _adminPasswordHasher.VerifyHashedPassword(admin, admin.PasswordHash, model.Password);
            if (adminPasswordCheck != PasswordVerificationResult.Failed)
            {
                await SignInAdminAsync(admin);
                this.SetToastSuccess("Connexion admin reussie.");

                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }
        }

        var candidate = await _context.CandidateAccounts
            .Include(a => a.Candidat)
            .FirstOrDefaultAsync(a => a.Email == normalizedEmail);

        if (candidate?.Candidat == null)
        {
            ModelState.AddModelError(string.Empty, "Email ou mot de passe invalide.");
            return View(model);
        }

        var candidatePasswordCheck = _candidatePasswordHasher.VerifyHashedPassword(candidate, candidate.PasswordHash, model.Password);
        if (candidatePasswordCheck == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Email ou mot de passe invalide.");
            return View(model);
        }

        await SignInCandidateAsync(candidate, candidate.Candidat);
        this.SetToastSuccess("Connexion candidat reussie.");

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Offres", "CandidatePortal");
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    public IActionResult RedirectByRole()
    {
        if (User.IsInRole(AppRoles.Admin))
        {
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction("Offres", "CandidatePortal");
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        this.SetToastSuccess("Deconnexion reussie.");
        return RedirectToAction(nameof(Login));
    }

    private async Task SignInAdminAsync(AdminAccount admin)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new(ClaimTypes.Name, admin.Email),
            new(ClaimTypes.Email, admin.Email),
            new(ClaimTypes.Role, AppRoles.Admin)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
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
}