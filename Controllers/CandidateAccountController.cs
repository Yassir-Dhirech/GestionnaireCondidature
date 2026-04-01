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

public class CandidateAccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<CandidateAccount> _passwordHasher = new();

    public CandidateAccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View(new CandidateRegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public async Task<IActionResult> Register(CandidateRegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedEmail = model.Email.Trim().ToLowerInvariant();
        var emailExists = await _context.CandidateAccounts.AnyAsync(a => a.Email == normalizedEmail);
        if (emailExists)
        {
            ModelState.AddModelError(nameof(model.Email), "Cet email existe deja.");
            return View(model);
        }

        var candidat = new Candidat
        {
            Nom = model.Nom.Trim(),
            Prenom = model.Prenom.Trim(),
            Email = normalizedEmail,
            Telephone = model.Telephone.Trim()
        };

        var account = new CandidateAccount
        {
            Email = normalizedEmail,
            Candidat = candidat
        };

        account.PasswordHash = _passwordHasher.HashPassword(account, model.Password);

        _context.CandidateAccounts.Add(account);
        await _context.SaveChangesAsync();

        await SignInCandidateAsync(account, candidat);

        this.SetToastSuccess("Compte candidat cree. Bienvenue.");
        return RedirectToAction("Offres", "CandidatePortal");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return RedirectToAction("Login", "Auth", new { returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [AllowAnonymous]
    public IActionResult Login(CandidateLoginViewModel model, string? returnUrl = null)
    {
        return RedirectToAction("Login", "Auth", new { returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        this.SetToastSuccess("Deconnexion reussie.");
        return RedirectToAction("Index", "Home");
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
