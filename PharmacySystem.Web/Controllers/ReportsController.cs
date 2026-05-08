using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly PharmacyDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public ReportsController(PharmacyDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var userProfile = await _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId);

        ViewBag.TotalPharmacies = 0;
        ViewBag.TotalCompanies = 0;
        ViewBag.TotalDrugs = 0;
        ViewBag.ActiveTotal = 0;
        ViewBag.CategoryCounts = new Dictionary<string, int>();

        if (User.IsInRole("Admin"))
        {
            ViewBag.TotalPharmacies = await _context.Pharmacies.CountAsync();
            ViewBag.TotalCompanies = await _context.Companies.CountAsync();
            ViewBag.TotalDrugs = await _context.Drugs.CountAsync();
            ViewBag.ActiveTotal = await _context.Drugs.CountAsync(d => d.IsActive);
        }
        else if (userProfile?.UserType == PharmacySystem.Domain.Entities.UserType.PharmacyManager || User.IsInRole("Pharmacy"))
        {
            int pharmId = userProfile?.PharmacyId ?? 0;
            ViewBag.TotalDrugs = await _context.Drugs.CountAsync(d => d.PharmacyId == pharmId);
            ViewBag.ActiveTotal = await _context.Drugs.CountAsync(d => d.PharmacyId == pharmId && d.IsActive);
        }
        else if (userProfile?.UserType == PharmacySystem.Domain.Entities.UserType.CompanyManager || User.IsInRole("Company"))
        {
            int compId = userProfile?.CompanyId ?? 0;
            ViewBag.TotalDrugs = await _context.Drugs.CountAsync(d => d.CompanyId == compId);
            ViewBag.ActiveTotal = await _context.Drugs.CountAsync(d => d.CompanyId == compId && d.IsActive);
        }

        return View();
    }

    public async Task<IActionResult> RatingsReport()
    {
        var ratings = await _context.UserRatings.OrderByDescending(r => r.CreatedAt).ToListAsync();
        var userIds = ratings.Select(r => r.UserId).Distinct().ToList();
        var users = await _context.Users.Where(u => userIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.UserName);

        ViewBag.UsersMap = users;

        // Fetch display names for the entities
        var drugIds = ratings.Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Drug).Select(r => r.EntityId).Distinct().ToList();
        var pharmacyIds = ratings.Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Pharmacy).Select(r => r.EntityId).Distinct().ToList();
        var companyIds = ratings.Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Company).Select(r => r.EntityId).Distinct().ToList();

        var drugs = await _context.Drugs.Where(d => drugIds.Contains(d.Id)).ToDictionaryAsync(d => d.Id, d => d.TradeNameAr);
        var pharmacies = await _context.Pharmacies.Where(p => pharmacyIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.PharmacyNameAr);
        var companies = await _context.Companies.Where(c => companyIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, c => c.CompanyNameAr);

        ViewBag.DrugsMap = drugs;
        ViewBag.PharmaciesMap = pharmacies;
        ViewBag.CompaniesMap = companies;

        return View(ratings);
    }
}




