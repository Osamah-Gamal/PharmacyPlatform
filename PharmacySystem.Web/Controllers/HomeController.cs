using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Web.Models;
using Microsoft.AspNetCore.Identity;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using PharmacySystem.Application.Services;
using Microsoft.EntityFrameworkCore;

namespace PharmacySystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly IDrugService _drugService;
    private readonly IPharmacyService _pharmacyService;
    private readonly ICompanyService _companyService;
    private readonly ILogger<HomeController> _logger;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly ISubscriptionService _subscriptionService;

    public HomeController(
        IDrugService drugService,
        IPharmacyService pharmacyService,
        ICompanyService companyService,
        ILogger<HomeController> logger,
        UserManager<IdentityUser> userManager,
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        ISubscriptionService subscriptionService)
    {
        _drugService = drugService;
        _pharmacyService = pharmacyService;
        _companyService = companyService;
        _logger = logger;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _subscriptionService = subscriptionService;
    }

    public async Task<IActionResult> Index()
    {
        var pharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
        var companies = await _unitOfWork.Companies.GetAllAsync();
        var drugs = await _unitOfWork.Drugs.GetAllAsync();
        var users = await _userManager.Users.ToListAsync();

        // Filter pharmacies and companies with active subscriptions
        var featuredPharmacies = new List<PharmacySystem.Application.DTOs.PharmacyDto>();
        foreach (var p in pharmacies.Where(p => p.IsActive))
        {
            var sub = await _subscriptionService.GetActiveSubscriptionAsync(p.Id, false);
            if (sub != null && sub.EndDate > DateTime.Now)
            {
                featuredPharmacies.Add(new PharmacySystem.Application.DTOs.PharmacyDto
                {
                    Id = p.Id,
                    PharmacyNameAr = p.PharmacyNameAr,
                    CityAr = p.CityAr,
                    District = p.District,
                    Status = p.Status,
                    Logo = p.Logo
                });
            }
        }

        var topManufacturers = new List<PharmacySystem.Application.DTOs.CompanyDto>();
        foreach (var c in companies.Where(c => c.Status == "Active"))
        {
            var sub = await _subscriptionService.GetActiveSubscriptionAsync(c.Id, true);
            if (sub != null && sub.EndDate > DateTime.Now)
            {
                topManufacturers.Add(new PharmacySystem.Application.DTOs.CompanyDto
                {
                    Id = c.Id,
                    CompanyNameAr = c.CompanyNameAr,
                    CountryAr = c.CountryAr,
                    Status = c.Status,
                    Logo = c.Logo
                });
            }
        }

        // Calculate real statistics from database
        var activePharmaciesCount = 0;
        foreach (var p in pharmacies.Where(p => p.IsActive))
        {
            var sub = await _subscriptionService.GetActiveSubscriptionAsync(p.Id, false);
            if (sub != null && sub.EndDate > DateTime.Now)
            {
                activePharmaciesCount++;
            }
        }

        var activeCompaniesCount = 0;
        foreach (var c in companies.Where(c => c.Status == "Active"))
        {
            var sub = await _subscriptionService.GetActiveSubscriptionAsync(c.Id, true);
            if (sub != null && sub.EndDate > DateTime.Now)
            {
                activeCompaniesCount++;
            }
        }

        var activeDrugsCount = drugs.Count(d => d.IsActive && !d.IsForbidden);
        var totalUsersCount = users.Count;

        var model = new HomeViewModel
        {
            FeaturedPharmacies = featuredPharmacies,
            TopManufacturers = topManufacturers,
            TotalPharmacies = activePharmaciesCount,
            TotalCompanies = activeCompaniesCount,
            TotalDrugs = activeDrugsCount,
            TotalUsers = totalUsersCount,
            AllPharmacies = featuredPharmacies, // Store all for filtering
            AllCompanies = topManufacturers // Store all for filtering
        };

        return View(model);
    }

    // API endpoint for real-time search
    [HttpGet]
    public async Task<IActionResult> SearchApi(string searchTerm, string type = "all")
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return Json(new { pharmacies = new List<object>(), companies = new List<object>(), drugs = new List<object>() });
        }

        var result = new SearchApiResult();

        // Search in Pharmacies
        if (type == "all" || type == "pharmacies")
        {
            var allPharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
            var pharmaciesList = new List<object>();

            foreach (var p in allPharmacies.Where(p => p.IsActive))
            {
                var sub = await _subscriptionService.GetActiveSubscriptionAsync(p.Id, false);
                if (sub != null && sub.EndDate > DateTime.Now)
                {
                    if (p.PharmacyNameAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                        p.CityAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                        p.District?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        pharmaciesList.Add(new
                        {
                            id = p.Id,
                            name = p.PharmacyNameAr,
                            city = p.CityAr,
                            district = p.District,
                            logo = p.Logo,
                            type = "pharmacy"
                        });
                    }
                }
            }

            result.Pharmacies = pharmaciesList;
        }

        // Search in Companies
        if (type == "all" || type == "companies")
        {
            var allCompanies = await _unitOfWork.Companies.GetAllAsync();
            var companiesList = new List<object>();

            foreach (var c in allCompanies.Where(c => c.Status == "Active"))
            {
                var sub = await _subscriptionService.GetActiveSubscriptionAsync(c.Id, true);
                if (sub != null && sub.EndDate > DateTime.Now)
                {
                    if (c.CompanyNameAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                        c.CountryAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                        c.CityAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true)
                    {
                        companiesList.Add(new
                        {
                            id = c.Id,
                            name = c.CompanyNameAr,
                            country = c.CountryAr,
                            logo = c.Logo,
                            type = "company"
                        });
                    }
                }
            }

            result.Companies = companiesList;
        }

        // Search in Drugs
        if (type == "all" || type == "drugs")
        {
            var allDrugs = await _unitOfWork.Drugs.GetAllAsync();
            var drugsList = new List<object>();

            foreach (var d in allDrugs.Where(d => d.IsActive && !d.IsForbidden))
            {
                if (d.TradeNameAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                    d.ScientificNameAr?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true ||
                    d.DrugCode?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) == true)
                {
                    drugsList.Add(new
                    {
                        id = d.Id,
                        name = d.TradeNameAr,
                        scientificName = d.ScientificNameAr,
                        price = d.Price,
                        currency = d.Currency,
                        image = d.MainImage,
                        type = "drug"
                    });
                }
            }

            result.Drugs = drugsList;
        }

        return Json(result);
    }

    // Rest of your existing methods...
    public IActionResult Privacy() => View();

    [Authorize]
    public async Task<IActionResult> Favorites()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null) return Challenge();

        var favs = await _unitOfWork.UserFavorites.GetAllAsync();
        var userFavs = favs.Where(f => f.UserId == userId).OrderByDescending(f => f.CreatedAt).ToList();

        var pharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
        var companies = await _unitOfWork.Companies.GetAllAsync();
        var drugs = await _unitOfWork.Drugs.GetAllAsync();

        ViewBag.Pharmacies = pharmacies.ToList();
        ViewBag.Companies = companies.ToList();
        ViewBag.Drugs = drugs.ToList();

        return View(userFavs);
    }

    public async Task<IActionResult> AboutUs()
    {
        var settings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault() ?? new SystemSettings();
        return View(settings);
    }

    public async Task<IActionResult> ContactUs()
    {
        var settings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault() ?? new SystemSettings();

        if (User.IsInRole("Admin"))
        {
            var contactMessages = await _unitOfWork.Feedbacks.GetAllAsync();
            ViewBag.ContactMessages = contactMessages.Where(f => f.FeedbackType == "ContactForm").OrderByDescending(f => f.CreatedAt).ToList();
        }

        return View(settings);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Messages()
    {
        var contactMessages = await _unitOfWork.Feedbacks.GetAllAsync();
        var messages = contactMessages.Where(f => f.FeedbackType == "ContactForm").OrderByDescending(f => f.CreatedAt).ToList();

        var userNames = new Dictionary<string, string>();
        var userProfiles = await _unitOfWork.UserProfiles.GetAllAsync();

        foreach (var message in messages.Where(m => !string.IsNullOrEmpty(m.UserId)).Select(m => m.UserId).Distinct())
        {
            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(message);
            if (profile != null && !string.IsNullOrWhiteSpace(profile.FullNameAr))
            {
                userNames[message] = profile.FullNameAr;
                continue;
            }

            var user = await _userManager.FindByIdAsync(message);
            userNames[message] = user?.UserName ?? user?.Email ?? message;
        }

        ViewBag.ContactMessages = messages;
        ViewBag.MessageSenders = userNames;
        return View();
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> MessageDetails(int id)
    {
        var message = await _unitOfWork.Feedbacks.GetByIdAsync(id);
        if (message == null) return NotFound();

        var senderName = "مجهول";
        if (message.FeedbackType == "ContactForm" && !string.IsNullOrEmpty(message.Pros))
        {
            senderName = message.Pros;
        }
        else if (!string.IsNullOrEmpty(message.UserId))
        {
            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(message.UserId);
            if (profile != null && !string.IsNullOrWhiteSpace(profile.FullNameAr))
            {
                senderName = profile.FullNameAr;
            }
            else
            {
                var user = await _userManager.FindByIdAsync(message.UserId);
                senderName = user?.UserName ?? user?.Email ?? message.UserId;
            }
        }

        if (message.FeedbackType == "ContactForm" && !message.IsApproved)
        {
            message.IsApproved = true;
            _unitOfWork.Feedbacks.Update(message);
            await _unitOfWork.CompleteAsync();
        }

        return Json(new
        {
            message.Title,
            message.Comment,
            UserName = senderName,
            CreatedAt = message.CreatedAt.ToString("yyyy/MM/dd HH:mm"),
            message.FeedbackType,
            message.Rating
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ContactUs(string fullNameAr, string email, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(fullNameAr) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
        {
            TempData["Error"] = "يرجى ملء جميع الحقول الإلزامية.";
            return RedirectToAction(nameof(ContactUs));
        }

        var userId = _userManager.GetUserId(User) ?? "Anonymous";

        var feedback = new Feedback
        {
            UserId = userId,
            Title = subject ?? "رسالة تواصل",
            Comment = message,
            Pros = fullNameAr,
            Cons = email,
            FeedbackType = "ContactForm",
            Rating = 5,
            IsApproved = false,
            CreatedAt = DateTime.Now
        };

        await _unitOfWork.Feedbacks.AddAsync(feedback);
        await _unitOfWork.CompleteAsync();

        await _notificationService.SendNotificationToAdminsAsync(
            "رسالة تواصل جديدة",
            $"تم استلام رسالة جديدة من {fullNameAr}.",
            "ContactMessage",
            feedback.Id,
            "Feedback",
            "/Home/Messages");

        TempData["Success"] = "تم إرسال رسالتك بنجاح! شكراً لتواصلك معنا.";
        return RedirectToAction(nameof(ContactUs));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class SearchApiResult
{
    public List<object> Pharmacies { get; set; } = new();
    public List<object> Companies { get; set; } = new();
    public List<object> Drugs { get; set; } = new();
}