using GestionCandidatures.Data;
using GestionCandidatures.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace GestionCandidatures.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.NbCandidats = await _context.Candidats.CountAsync();
        ViewBag.NbOffres = await _context.Offres.CountAsync();
        ViewBag.NbCandidatures = await _context.Candidatures.CountAsync();

        var statusData = await _context.Candidatures
            .GroupBy(c => c.Statut)
            .Select(g => new
            {
                Label = g.Key,
                Count = g.Count()
            })
            .OrderBy(x => x.Label)
            .ToListAsync();

        ViewBag.StatusLabels = statusData.Select(x => x.Label).ToList();
        ViewBag.StatusCounts = statusData.Select(x => x.Count).ToList();

        var now = DateTime.Today;
        var monthKeys = Enumerable.Range(0, 6)
            .Select(i => new DateTime(now.Year, now.Month, 1).AddMonths(-5 + i))
            .ToList();

        var monthlyData = await _context.Candidatures
            .Where(c => c.DateCandidature >= monthKeys.First())
            .GroupBy(c => new { c.DateCandidature.Year, c.DateCandidature.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count()
            })
            .ToListAsync();

        var monthlyLabels = monthKeys
            .Select(d => d.ToString("MMM yyyy", CultureInfo.GetCultureInfo("fr-FR")))
            .ToList();

        var monthlyCounts = monthKeys
            .Select(d => monthlyData.FirstOrDefault(x => x.Year == d.Year && x.Month == d.Month)?.Count ?? 0)
            .ToList();

        ViewBag.MonthlyLabels = monthlyLabels;
        ViewBag.MonthlyCounts = monthlyCounts;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}