using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class CompanyController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public CompanyController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _env = env;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var companies = (await _unitOfWork.Companies.GetAllAsync()).ToList();

        if (User.IsInRole("Admin"))
        {
            return View(companies);
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null) return View(companies);

        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);

        // Company managers should see all companies they manage in a list
        if (User.IsInRole("Company"))
        {
            var myCompanies = companies.Where(c => c.ManagerUserId == userId || c.Id == userProfile?.CompanyId).ToList();
            return View(myCompanies);
        }

        // Anyone else can view the list of active companies (public browsing)
        return View(companies.Where(c => c.IsActive).ToList());
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null) return NotFound();

        // جلب جميع أدوية الشركة
        var allDrugs = await _unitOfWork.Drugs.GetAllAsync();
        var companyDrugs = allDrugs
            .Where(d => d.CompanyId == id)
            .ToList();

        if (!User.IsInRole("Admin"))
        {
            companyDrugs = companyDrugs.Where(d => !d.IsForbidden).ToList();
        }

        companyDrugs = companyDrugs.OrderByDescending(d => d.CreatedAt).ToList();

        // جلب معلومات إضافية عن الشركة
        var allProfiles = await _unitOfWork.CompanyProfiles.GetAllAsync();
        var companyProfile = allProfiles.FirstOrDefault(p => p.CompanyId == id);

        var allSubscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var subscriptions = allSubscriptions
            .Where(s => s.CompanyId == id)
            .OrderByDescending(s => s.CreatedAt)
            .ToList();

        // التحقق من حالة المستخدم للرسائل
        var userId = _userManager.GetUserId(User);
        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        var currentUserVerified = userProfile?.IsVerified == true;

        // التحقق من صلاحيات المستخدم
        var canManageCompany = User.IsInRole("Admin") ||
                               (User.IsInRole("Company") && (company.ManagerUserId == userId || userProfile?.CompanyId == id));

        // العثور على مدير الشركة للرسائل
        var managerId = company.ManagerUserId;
        if (string.IsNullOrEmpty(managerId) && companyProfile != null)
        {
            var manager = (await _unitOfWork.UserProfiles.GetAllAsync())
                .FirstOrDefault(u => u.CompanyId == id && u.UserType == UserType.CompanyManager);
            managerId = manager?.UserId;
        }

        ViewBag.CompanyDrugs = companyDrugs;
        ViewBag.CompanyProfile = companyProfile;
        ViewBag.CompanySubscriptions = subscriptions;
        ViewBag.CanManageCompany = canManageCompany;
        ViewBag.CurrentUserVerified = currentUserVerified;
        ViewBag.ManagerId = managerId;

        // Interactive states
        var allRatings = await _unitOfWork.UserRatings.GetAllAsync();
        var companyRatings = allRatings
            .Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Company && r.EntityId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        // Manual join if navigation is not being tracked yet
        var profiles = await _unitOfWork.UserProfiles.GetAllAsync();
        foreach (var r in companyRatings)
        {
            r.UserProfile = profiles.FirstOrDefault(p => p.UserId == r.UserId);
        }

        ViewBag.CompanyRatings = companyRatings;
        ViewBag.AverageRating = companyRatings.Any() ? Math.Round(companyRatings.Average(r => r.Score), 1) : 0;
        ViewBag.RatersCount = companyRatings.Count;

        if (userId != null)
        {
            var fav = await _unitOfWork.UserFavorites.GetAllAsync();
            ViewBag.IsFavorite = fav.Any(f => f.UserId == userId && f.EntityType == PharmacySystem.Domain.Enums.EntityType.Company && f.EntityId == id);
            ViewBag.UserRating = companyRatings.FirstOrDefault(r => r.UserId == userId)?.Score ?? 0;
        }

        return View(company);
    }

    public IActionResult Create() 
    {
        if (!User.IsInRole("Admin")) return Forbid();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Company company, IFormFile? logoFile)
    {
        if (!User.IsInRole("Admin")) return Forbid();

        ModelState.Clear();
        if (string.IsNullOrWhiteSpace(company.CompanyNameAr)) ModelState.AddModelError("CompanyNameAr", "اسم الشركة مطلوب");
        if (string.IsNullOrWhiteSpace(company.CountryAr)) ModelState.AddModelError("CountryAr", "الدولة مطلوبة");

        if (ModelState.IsValid)
        {
            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "companies");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(logoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }
                company.Logo = "/uploads/companies/" + uniqueFileName;
            }

            company.CreatedAt = DateTime.Now;
            company.Status = "Active";
            company.IsActive = true;
            company.OpeningTime = company.OpeningTime;
            company.ClosingTime = company.ClosingTime;
            company.WorkingDays = company.WorkingDays;
            await _unitOfWork.Companies.AddAsync(company);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(company);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null) return NotFound();

        // Strict Manager Security Check
        var userId = _userManager.GetUserId(User);
        var canEdit = User.IsInRole("Admin") || company.ManagerUserId == userId;
        
        if (!canEdit)
        {
            return Forbid();
        }

        return View(company);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Company company, IFormFile? logoFile)
    {
        var existing = await _unitOfWork.Companies.GetByIdAsync(company.Id);
        if (existing == null) return NotFound();

        // Strict Manager Security Check
        var userId = _userManager.GetUserId(User);
        var canEdit = User.IsInRole("Admin") || existing.ManagerUserId == userId;

        if (!canEdit)
        {
            return Forbid();
        }

        ModelState.Clear();
        if (string.IsNullOrWhiteSpace(company.CompanyNameAr)) ModelState.AddModelError("CompanyNameAr", "اسم الشركة مطلوب");
        if (string.IsNullOrWhiteSpace(company.CountryAr)) ModelState.AddModelError("CountryAr", "الدولة مطلوبة");

        if (ModelState.IsValid)
        {
            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "companies");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(logoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }
                existing.Logo = "/uploads/companies/" + uniqueFileName;
            }

            existing.CompanyNameAr = company.CompanyNameAr;
            existing.CommercialRegister = company.CommercialRegister;
            existing.TaxNumber = company.TaxNumber;
            existing.CountryAr = company.CountryAr;
            existing.CityAr = company.CityAr;
            existing.AddressAr = company.AddressAr;
            existing.Phone = company.Phone;
            existing.Email = company.Email;
            existing.Website = company.Website;
            existing.DescriptionAr = company.DescriptionAr;
            existing.ContactInfo = company.ContactInfo;
            existing.OpeningTime = company.OpeningTime;
            existing.ClosingTime = company.ClosingTime;
            existing.WorkingDays = company.WorkingDays;
            existing.UpdatedAt = DateTime.Now;

            _unitOfWork.Companies.Update(existing);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(company);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Manufacturers()
    {
        var companies = await _unitOfWork.Companies.GetAllAsync();
        // Manufacturers are just companies in this simplified model, 
        // but we can distinguish them if needed. For now, show all.
        return View(companies);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null) return NotFound();

        // Security Check
        var userId = _userManager.GetUserId(User);
        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        var canManage = User.IsInRole("Admin") || company.ManagerUserId == userId || userProfile?.CompanyId == id;

        if (!canManage)
        {
            return Forbid();
        }

        company.IsActive = !company.IsActive;
        company.Status = company.IsActive ? "Active" : "Inactive";
        company.UpdatedAt = DateTime.Now;

        _unitOfWork.Companies.Update(company);
        await _unitOfWork.CompleteAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null) return NotFound();

        // 1. Delete all drugs belonging to this company
        var drugs = (await _unitOfWork.Drugs.GetAllAsync()).Where(d => d.CompanyId == id).ToList();
        foreach (var drug in drugs)
            _unitOfWork.Drugs.Delete(drug);

        // 2. Delete all subscriptions (and their payments) for this company
        var subscriptions = (await _unitOfWork.Subscriptions.GetAllAsync()).Where(s => s.CompanyId == id).ToList();
        foreach (var sub in subscriptions)
        {
            var payments = (await _unitOfWork.Payments.GetAllAsync()).Where(p => p.SubscriptionId == sub.Id).ToList();
            foreach (var payment in payments)
                _unitOfWork.Payments.Delete(payment);
            _unitOfWork.Subscriptions.Delete(sub);
        }

        // 3. Delete company profile
        var profiles = (await _unitOfWork.CompanyProfiles.GetAllAsync()).Where(p => p.CompanyId == id).ToList();
        foreach (var profile in profiles)
            _unitOfWork.CompanyProfiles.Delete(profile);

        // 4. Unlink users from this company
        var users = (await _unitOfWork.UserProfiles.GetAllAsync()).Where(u => u.CompanyId == id).ToList();
        foreach (var user in users)
        {
            user.CompanyId = null;
            _unitOfWork.UserProfiles.Update(user);
        }

        await _unitOfWork.CompleteAsync();

        // 5. Hard delete the company and its logo file
        if (!string.IsNullOrEmpty(company.Logo))
        {
            var logoPath = Path.Combine(_env.WebRootPath, company.Logo.TrimStart('/'));
            if (System.IO.File.Exists(logoPath))
            {
                try { System.IO.File.Delete(logoPath); } catch { }
            }
        }
        _unitOfWork.Companies.Delete(company);
        await _unitOfWork.CompleteAsync();

        TempData["Success"] = "تم حذف الشركة وجميع بياناتها المرتبطة بنجاح.";
        return RedirectToAction(nameof(Index));
    }
}

