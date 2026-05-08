using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Application.Interfaces;

using ClosedXML.Excel;
using System.Data;
using System.Text.Encodings.Web;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class DrugController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IDrugAIService _aiService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<DrugController> _logger;
    private readonly IWebHostEnvironment _env;

    public DrugController(
        IUnitOfWork unitOfWork,
        UserManager<IdentityUser> userManager,
        IDrugAIService aiService,
        INotificationService notificationService,
        ILogger<DrugController> logger,
        IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _aiService = aiService;
        _notificationService = notificationService;
        _logger = logger;
        _env = env;
    }

    private async Task<UserProfile?> EnsureUserProfileAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId)) return null;
        
        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        
        if (userProfile == null || (userProfile.PharmacyId == null && userProfile.CompanyId == null))
        {
            var p = (await _unitOfWork.Pharmacies.GetAllAsync()).FirstOrDefault(x => x.ManagerUserId == userId);
            var c = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault(x => x.ManagerUserId == userId);
            
            if (p != null || c != null)
            {
                if (userProfile == null)
                {
                    userProfile = new UserProfile { UserId = userId, FullNameAr = User.Identity?.Name ?? "مدير" };
                    if (p != null) { userProfile.PharmacyId = p.Id; userProfile.UserType = UserType.PharmacyManager; }
                    if (c != null) { userProfile.CompanyId = c.Id; userProfile.UserType = UserType.CompanyManager; }
                    await _unitOfWork.UserProfiles.AddAsync(userProfile);
                }
                else
                {
                    if (p != null) { userProfile.PharmacyId = p.Id; userProfile.UserType = UserType.PharmacyManager; }
                    if (c != null) { userProfile.CompanyId = c.Id; userProfile.UserType = UserType.CompanyManager; }
                    _unitOfWork.UserProfiles.Update(userProfile);
                }
                await _unitOfWork.CompleteAsync();
            }
        }
        return userProfile;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(int? pharmacyId, int? companyId, string? searchQuery, int? categoryId, int? manufacturerId)
    {
        var currentUserId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(currentUserId);

        if (!User.IsInRole("Admin") && User.Identity?.IsAuthenticated == true)
        {
            if (profile != null)
            {
                if (profile.PharmacyId.HasValue) { pharmacyId = profile.PharmacyId.Value; companyId = null; }
                else if (profile.CompanyId.HasValue) { companyId = profile.CompanyId.Value; pharmacyId = null; }
            }
        }

        // Remove mandatory redirect to allow viewing ALL drugs as a "Drug Directory"
        // if (!pharmacyId.HasValue && !companyId.HasValue) return RedirectToAction("Index", "Home");

        var drugs = await _unitOfWork.Drugs.GetAllWithDetailsAsync();

        var categories = await _unitOfWork.DrugCategories.GetAllAsync();
        var manufacturers = await _unitOfWork.Manufacturers.GetAllAsync();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "CategoryNameAr", categoryId);
        ViewBag.Manufacturers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(manufacturers, "Id", "NameAr", manufacturerId);
        ViewBag.SearchQuery = searchQuery;
        ViewBag.SelectedCategoryId = categoryId;
        ViewBag.SelectedManufacturerId = manufacturerId;

        if (!string.IsNullOrEmpty(searchQuery))
        {
            var lowerQuery = searchQuery.ToLower();
            drugs = drugs.Where(d =>
                (d.TradeNameAr != null && d.TradeNameAr.ToLower().Contains(lowerQuery)) ||
                (d.ScientificNameAr != null && d.ScientificNameAr.ToLower().Contains(lowerQuery)) ||
                (d.DescriptionAr != null && d.DescriptionAr.ToLower().Contains(lowerQuery)) ||
                (d.DrugCode != null && d.DrugCode.ToLower().Contains(lowerQuery))
            ).ToList();
        }

        if (categoryId.HasValue)
        {
            drugs = drugs.Where(d => d.CategoryId == categoryId.Value).ToList();
        }

        if (manufacturerId.HasValue)
        {
            drugs = drugs.Where(d => d.ManufacturerId == manufacturerId.Value).ToList();
        }

        // Filter out forbidden drugs for non-admin users
        if (!User.IsInRole("Admin"))
        {
            drugs = drugs.Where(d => !d.IsForbidden).ToList();
        }
        
        if (pharmacyId.HasValue)
        {
            drugs = drugs.Where(d => d.PharmacyId == pharmacyId.Value).ToList();
            ViewBag.EntityType = "Pharmacy";
            ViewBag.EntityId = pharmacyId.Value;
        }
        else if (companyId.HasValue)
        {
            drugs = drugs.Where(d => d.CompanyId == companyId.Value).ToList();
            ViewBag.EntityType = "Company";
            ViewBag.EntityId = companyId.Value;
        }

        ViewBag.UserPharmacyId = profile?.PharmacyId;
        ViewBag.UserCompanyId = profile?.CompanyId;

        return View(drugs);
    }

    [AllowAnonymous]
    [Route("Drug/Search")]
    public async Task<IActionResult> Search(string query)
    {
        ViewBag.Query = query;
        var drugs = await _unitOfWork.Drugs.GetAllAsync();
        var currentUserId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(currentUserId);
        
        // Filter out forbidden drugs for non-admin users
        if (!User.IsInRole("Admin"))
        {
            drugs = drugs.Where(d => !d.IsForbidden).ToList();
        }
        
        if (!string.IsNullOrEmpty(query))
        {
            var lowerQuery = query.ToLower();
            drugs = drugs.Where(d => 
                (d.TradeNameAr != null && d.TradeNameAr.Contains(query)) ||
                (d.ScientificNameAr != null && d.ScientificNameAr.Contains(query)) ||
                (d.DescriptionAr != null && d.DescriptionAr.ToLower().Contains(lowerQuery)) ||
                (d.DrugCode != null && d.DrugCode.ToLower().Contains(lowerQuery))).ToList();
        }
        else
        {
            // If query is empty, it acts as a directory (Full List)
            // drugs stay as all drugs
        }

        return View(drugs);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdWithDetailsAsync(id);
        if (drug == null) return NotFound();

        if (drug.IsForbidden && !User.IsInRole("Admin"))
        {
            return NotFound();
        }

        if (drug.CategoryId.HasValue)
        {
            var category = await _unitOfWork.DrugCategories.GetByIdAsync(drug.CategoryId.Value);
            ViewBag.CategoryNameAr = category?.CategoryNameAr ?? "--";
        }
        if (drug.ManufacturerId.HasValue)
        {
            var manufacturer = await _unitOfWork.Manufacturers.GetByIdAsync(drug.ManufacturerId.Value);
            ViewBag.ManufacturerName = manufacturer?.NameAr ?? "--";
        }

        var detailsUserId = _userManager.GetUserId(User);
        var userProfile = await EnsureUserProfileAsync(detailsUserId);
        ViewBag.UserPharmacyId = userProfile?.PharmacyId;
        ViewBag.UserCompanyId = userProfile?.CompanyId;

        var allRatings = await _unitOfWork.UserRatings.GetAllAsync();
        var drugRatings = allRatings
            .Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Drug && r.EntityId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
            
        // Manual join if navigation is not being tracked yet or to be sure
        var profiles = await _unitOfWork.UserProfiles.GetAllAsync();
        foreach(var r in drugRatings)
        {
            r.UserProfile = profiles.FirstOrDefault(p => p.UserId == r.UserId);
        }

        ViewBag.DrugRatings = drugRatings;
        ViewBag.RatersCount = drugRatings.Count;
        ViewBag.AverageRating = drugRatings.Any() ? Math.Round(drugRatings.Average(r => r.Score), 1) : 0;

        if (detailsUserId != null)
        {
            var fav = await _unitOfWork.UserFavorites.GetAllAsync();
            ViewBag.IsFavorite = fav.Any(f => f.UserId == detailsUserId && f.EntityType == PharmacySystem.Domain.Enums.EntityType.Drug && f.EntityId == id);
            ViewBag.UserRating = drugRatings.FirstOrDefault(r => r.UserId == detailsUserId)?.Score ?? 0;
        }

        var alternatives = await _unitOfWork.DrugAlternatives.GetAllAsync();
        var drugAlternatives = alternatives.Where(a => a.DrugId == id).ToList();
        
        var allDrugs = await _unitOfWork.Drugs.GetAllAsync();
        foreach(var alt in drugAlternatives)
        {
            if (alt.AlternativeDrug == null)
            {
                alt.AlternativeDrug = allDrugs.FirstOrDefault(d => d.Id == alt.AlternativeDrugId);
            }
        }

        drugAlternatives = drugAlternatives
            .OrderByDescending(a => a.Priority)
            .ThenByDescending(a => a.SimilarityScore ?? 0)
            .ToList();

        ViewBag.Alternatives = drugAlternatives;
        ViewBag.AlternativeConditions = drugAlternatives
            .Select(a => a.Condition)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        return View(drug);
    }
    public async Task<IActionResult> ManageAlternatives(int id)
    {
        var drug = await _unitOfWork.Drugs.GetDrugWithAlternativesAsync(id);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId.HasValue && drug.PharmacyId != profile?.PharmacyId) return Forbid();
            if (drug.CompanyId.HasValue && drug.CompanyId != profile?.CompanyId) return Forbid();
        }

        var allDrugs = (await _unitOfWork.Drugs.GetAllAsync())
            .Where(d => d.Id != id)
            .OrderBy(d => d.TradeNameAr)
            .Select(d => new { Id = d.Id, Name = !string.IsNullOrEmpty(d.TradeNameAr) ? d.TradeNameAr : d.TradeName })
            .ToList();

        ViewBag.AvailableAlternatives = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(allDrugs, "Id", "Name");

        return View(drug);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAlternative(int drugId, int alternativeDrugId, string? alternativeType, string? condition, int priority, string? notes, bool isChildRestricted, bool isPregnancyRestricted, string? allergyWarnings, bool inPharmacyOnly)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(drugId);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId.HasValue && drug.PharmacyId != profile?.PharmacyId) return Forbid();
            if (drug.CompanyId.HasValue && drug.CompanyId != profile?.CompanyId) return Forbid();
        }

        if (drugId == alternativeDrugId)
        {
            TempData["ErrorMessage"] = "لا يمكن ربط الدواء بنفسه كبديل."; 
           return RedirectToAction(nameof(ManageAlternatives), new { id = drugId });
        }

        var existing = (await _unitOfWork.DrugAlternatives.GetAllAsync()).FirstOrDefault(a => a.DrugId == drugId && a.AlternativeDrugId == alternativeDrugId);
        if (existing != null)
        {
            TempData["ErrorMessage"] = "هذا البديل مرتبط بالفعل بالدواء.";
            return RedirectToAction(nameof(ManageAlternatives), new { id = drugId });
        }

        var alternative = new DrugAlternative
        {
            DrugId = drugId,
            AlternativeDrugId = alternativeDrugId,
            AlternativeType = alternativeType,
            Condition = condition,
            Priority = priority,
            Notes = notes,
            IsChildRestricted = isChildRestricted,
            IsPregnancyRestricted = isPregnancyRestricted,
            AllergyWarnings = allergyWarnings,
            InPharmacyOnly = inPharmacyOnly,
            CreatedAt = DateTime.Now,
            CreatedBy = userId
        };

        await _unitOfWork.DrugAlternatives.AddAsync(alternative);
        await _unitOfWork.CompleteAsync();

        TempData["SuccessMessage"] = "تم إضافة البديل بنجاح.";
        return RedirectToAction(nameof(ManageAlternatives), new { id = drugId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAlternative(int id)
    {
        var alternative = await _unitOfWork.DrugAlternatives.GetByIdAsync(id);
        if (alternative == null) return NotFound();

        var drug = await _unitOfWork.Drugs.GetByIdAsync(alternative.DrugId);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId.HasValue && drug.PharmacyId != profile?.PharmacyId) return Forbid();
            if (drug.CompanyId.HasValue && drug.CompanyId != profile?.CompanyId) return Forbid();
        }

        _unitOfWork.DrugAlternatives.Delete(alternative);
        await _unitOfWork.CompleteAsync();

        TempData["SuccessMessage"] = "تم إزالة البديل بنجاح.";
        return RedirectToAction(nameof(ManageAlternatives), new { id = alternative.DrugId });
    }

    private async Task PopulateDrugSelectListsAsync()
    {
        var isRTL = System.Globalization.CultureInfo.CurrentCulture.Name.StartsWith("ar");
        var categories = await _unitOfWork.DrugCategories.GetAllAsync() ?? new List<DrugCategory>();
        var manufacturers = await _unitOfWork.Manufacturers.GetAllAsync() ?? new List<Manufacturer>();
        var currencies = (await _unitOfWork.Currencies.GetAllAsync()).Where(c => c.IsActive).ToList() ?? new List<Currency>();
        var categoryList = categories.Select(c => new { 
            c.Id, 
            DisplayName = isRTL && !string.IsNullOrWhiteSpace(c.CategoryNameAr) ? c.CategoryNameAr : c.CategoryNameAr 
        });

        var manufacturerList = manufacturers.Select(m => new { 
            m.Id, 
            DisplayName = isRTL && !string.IsNullOrWhiteSpace(m.NameAr) ? m.NameAr : m.NameAr 
        });

        var currencyList = currencies.Select(c => new { 
            c.CurrencyCode, 
            DisplayName = isRTL && !string.IsNullOrWhiteSpace(c.CurrencyNameAr) ? c.CurrencyNameAr : c.CurrencyNameAr 
        });

        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categoryList, "Id", "DisplayName");
        ViewBag.Manufacturers = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(manufacturerList, "Id", "DisplayName");
        ViewBag.Currencies = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(currencyList, "CurrencyCode", "DisplayName");
    }

    public async Task<IActionResult> Create(int? pharmacyId, int? companyId)
    {
        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (!User.IsInRole("Admin"))
        {
            if (profile != null)
            {
                if (profile.PharmacyId.HasValue) { pharmacyId = profile.PharmacyId.Value; companyId = null; }
                else if (profile.CompanyId.HasValue) { companyId = profile.CompanyId.Value; pharmacyId = null; }
            }
            else { return Forbid(); }
        }

        if (!pharmacyId.HasValue && !companyId.HasValue) return RedirectToAction("Index", "Home");

        ViewBag.PharmacyId = pharmacyId;
        ViewBag.CompanyId = companyId;
        ViewBag.IsPharmacy = pharmacyId.HasValue;
        ViewBag.IsCompany = companyId.HasValue;

        await PopulateDrugSelectListsAsync();
        return View(new Drug());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Drug drug, string? action, IFormFile? mainImage)
    {
        var userId = _userManager.GetUserId(User);
        var userProfile = await EnsureUserProfileAsync(userId);

        if (userProfile == null && !User.IsInRole("Admin")) return Forbid();

        // Strict sanitization for IDs to prevent FK conflicts (0 is invalid for FKs)
        drug.PharmacyId = (drug.PharmacyId > 0) ? drug.PharmacyId : null;
        drug.CompanyId = (drug.CompanyId > 0) ? drug.CompanyId : null;
        drug.CategoryId = (drug.CategoryId > 0) ? drug.CategoryId : null;
        drug.ManufacturerId = (drug.ManufacturerId > 0) ? drug.ManufacturerId : null;

        // Ownership Verification & Auto-assign
        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId.HasValue && drug.PharmacyId != userProfile?.PharmacyId) return Forbid();
            if (drug.CompanyId.HasValue && drug.CompanyId != userProfile?.CompanyId) return Forbid();
            
            drug.PharmacyId ??= userProfile?.PharmacyId;
            drug.CompanyId ??= userProfile?.CompanyId;

            if (drug.PharmacyId == null && drug.CompanyId == null) return Forbid();
        }

        // Force assign primary English names to prevent NULL constraints
        drug.TradeName = !string.IsNullOrEmpty(drug.TradeName) ? drug.TradeName : (drug.TradeNameAr ?? "Unknown");
        drug.ScientificName = !string.IsNullOrEmpty(drug.ScientificName) ? drug.ScientificName : (drug.ScientificNameAr ?? "Unknown");


        if (ModelState.IsValid)
        {
            // Scoped Duplication Check (Strictly per Pharmacy/Company)
            var allDrugs = await _unitOfWork.Drugs.GetAllAsync();
            bool isDuplicate = allDrugs.Any(d => 
                d.PharmacyId == drug.PharmacyId && 
                d.CompanyId == drug.CompanyId &&
                ((!string.IsNullOrEmpty(drug.TradeNameAr) && d.TradeNameAr == drug.TradeNameAr) ||
                 (!string.IsNullOrEmpty(drug.DrugCode) && d.DrugCode == drug.DrugCode))
            );

            if (isDuplicate)
            {
                ModelState.AddModelError("", "عذراً، هذا الدواء موجود سابقاً في هذه الصيدلية/الشركة.");
                await PopulateDrugSelectListsAsync();
                ViewBag.IsPharmacy = drug.PharmacyId.HasValue;
                ViewBag.IsCompany = drug.CompanyId.HasValue;
                ViewBag.PharmacyId = drug.PharmacyId;
                ViewBag.CompanyId = drug.CompanyId;
                return View(drug);
            }

            var sysSettings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault();
            bool isForbidden = false;
            
            bool isPharmacyManager = userProfile?.UserType == UserType.PharmacyManager;
            bool isCompanyManager = userProfile?.UserType == UserType.CompanyManager;
            bool isAdmin = User.IsInRole("Admin");
            
            if ((isPharmacyManager || isCompanyManager || isAdmin) && sysSettings != null && sysSettings.EnableAiProhibitedCheck)
            {
                // 1. Check AI Service (Table based with multi-language support)
                isForbidden = await _aiService.IsDrugForbiddenAsync(null, drug.TradeNameAr, null, drug.ScientificNameAr);
                
                if (isForbidden)
                {
                    // Block everyone strictly as requested to "make the system block forbidden drugs"
                    bool isAllowedAdd = (isPharmacyManager && sysSettings.AllowPharmacyManagerForbiddenDrugAdd) || 
                                        (isCompanyManager && sysSettings.AllowCompanyManagerForbiddenDrugAdd);

                    var actionTaken = (isAllowedAdd && sysSettings.AllowManagerOverrideRequest) ? "Pending" : "Blocked";

                    await _unitOfWork.ProhibitedDrugLogs.AddAsync(new ProhibitedDrugLog
                    {
                        AttemptDate = DateTime.Now,
                        AttemptedDrugNameAr = $"{drug.TradeNameAr} ({drug.ScientificNameAr})",
                        ScientificNameAr = drug.ScientificNameAr,
                        AttemptedByUserId = userId,
                        PharmacyId = drug.PharmacyId,
                        CompanyId = drug.CompanyId,
                        ReasonAr = "Automated AI Match",
                        ActionTaken = actionTaken
                    });

                    string userFullName = userProfile?.FullNameAr ?? userId;
                    string facilityName = "منشأة غير محددة";
                    if (drug.PharmacyId.HasValue) {
                        var p = await _unitOfWork.Pharmacies.GetByIdAsync(drug.PharmacyId.Value);
                        facilityName = p != null ? $"صيدلية {p.PharmacyNameAr}" : facilityName;
                    } else if (drug.CompanyId.HasValue) {
                        var c = await _unitOfWork.Companies.GetByIdAsync(drug.CompanyId.Value);
                        facilityName = c != null ? $"شركة {c.CompanyNameAr}" : facilityName;
                    }

                    await _notificationService.SendNotificationToAdminsAsync(
                        "محاولة إضافة دواء محظور",
                        $"قام المستخدم {userFullName} في {facilityName} بمحاولة تقييد الدواء '{drug.TradeNameAr}' ({drug.ScientificNameAr}). يرجى المراجعة والاستجابة.",
                        "ProhibitedDrugAttempt", null, "/Settings/ProhibitedLogs", null);

                    if (!isAllowedAdd || !sysSettings.AllowManagerOverrideRequest)
                    {
                        await _unitOfWork.CompleteAsync();
                        TempData["ErrorMessage"] = " تم منع إضافة هذا الدواء فوراً بناءً على سياسة الأمان الخاصة بالأدوية المحظورة.";
                        return RedirectToAction(nameof(Index), new { pharmacyId = drug.PharmacyId, companyId = drug.CompanyId });
                    }

                    drug.IsForbidden = true;
                    drug.IsActive = false;
                    TempData["SuccessMessage"] = "تم استلام الدواء وهو الآن [قيد المراجعة] لمطابقته الأدوية المحظورة.";
                }
            }

            if (mainImage != null && mainImage.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "drugs");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(mainImage.FileName);
                using (var stream = new FileStream(Path.Combine(uploadsFolder, uniqueFileName), FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }
                drug.MainImage = "/uploads/drugs/" + uniqueFileName;
            }

            drug.CreatedAt = DateTime.Now;
            drug.CreatedBy = userId;
            if (drug.IsForbidden && drug.IsActive) 
                drug.IsActive = false; // Never override pending validation 
            else if (!drug.IsForbidden && !drug.IsActive) 
                drug.IsActive = true;

            await _unitOfWork.Drugs.AddAsync(drug);
            await _unitOfWork.CompleteAsync();

            if (TempData["SuccessMessage"] == null)
                TempData["Success"] = HtmlEncoder.Default.Encode("تم إضافة الدواء بنجاح!");
                
            return RedirectToAction(nameof(Index), new { pharmacyId = drug.PharmacyId, companyId = drug.CompanyId });
        }

        await PopulateDrugSelectListsAsync();
        return View(drug);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(id);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);
        
        // Ownership check
        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId != profile?.PharmacyId && drug.CompanyId != profile?.CompanyId)
                return Forbid();
        }

        ViewBag.PharmacyId = drug.PharmacyId;
        ViewBag.CompanyId = drug.CompanyId;
        await PopulateDrugSelectListsAsync();
        return View(drug);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Drug drug, IFormFile? mainImage)
    {
        var existing = await _unitOfWork.Drugs.GetByIdAsync(drug.Id);
        if (existing == null) return NotFound();

        // Ownership check
        var profile = await EnsureUserProfileAsync(_userManager.GetUserId(User));
        if (!User.IsInRole("Admin"))
        {
            if (existing.PharmacyId != profile?.PharmacyId && existing.CompanyId != profile?.CompanyId)
                return Forbid();
        }

        if (ModelState.IsValid)
        {
            if (mainImage != null && mainImage.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "drugs");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(mainImage.FileName);
                using (var stream = new FileStream(Path.Combine(uploadsFolder, uniqueFileName), FileMode.Create))
                {
                    await mainImage.CopyToAsync(stream);
                }
                existing.MainImage = "/uploads/drugs/" + uniqueFileName;
            }

            // تحديث فقط حالة الحظر إذا كان الدواء فعلاً محظوراً
            var userId = _userManager.GetUserId(User);
            var userProfile = await EnsureUserProfileAsync(userId);
            var sysSettings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault();
            bool isPharmacyManager = userProfile?.UserType == UserType.PharmacyManager;
            bool isCompanyManager = userProfile?.UserType == UserType.CompanyManager;
            bool isAdmin = User.IsInRole("Admin");

            if ((isPharmacyManager || isCompanyManager || isAdmin) && sysSettings != null && sysSettings.EnableAiProhibitedCheck)
            {
                bool isForbidden = await _aiService.IsDrugForbiddenAsync(null, drug.TradeNameAr, null, drug.ScientificNameAr);
                if (isForbidden)
                {
                    bool isAllowedAdd = (isPharmacyManager && sysSettings.AllowPharmacyManagerForbiddenDrugAdd) || 
                                        (isCompanyManager && sysSettings.AllowCompanyManagerForbiddenDrugAdd);

                    var actionTaken = (isAllowedAdd && sysSettings.AllowManagerOverrideRequest) ? "Pending" : "Blocked";

                    await _unitOfWork.ProhibitedDrugLogs.AddAsync(new ProhibitedDrugLog
                    {
                        AttemptDate = DateTime.Now,
                        AttemptedDrugNameAr = $"{drug.TradeNameAr} ({drug.ScientificNameAr}) (تعديل)",
                        ScientificNameAr = drug.ScientificNameAr,
                        AttemptedByUserId = userId,
                        PharmacyId = existing.PharmacyId,
                        CompanyId = existing.CompanyId,
                        ReasonAr = "Automated AI Match (Edit)",
                        ActionTaken = actionTaken
                    });

                    await _notificationService.SendNotificationToAdminsAsync(
                        "محاولة تعديل دواء إلى محظور",
                        $"قام المستخدم {userId} بتعديل دواء ليطابق مواصفات محظورة '{drug.TradeNameAr}'. الرجاء مراجعة السجل.",
                        "ProhibitedDrugAttempt", null, "/ProhibitedDrugs/Logs", null);

                    if (!isAllowedAdd || !sysSettings.AllowManagerOverrideRequest)
                    {
                        await _unitOfWork.CompleteAsync();
                        TempData["ErrorMessage"] = " تم منع تعديل هذا الدواء لأنه يطابق تصنيف الأدوية المحظورة.";
                        return RedirectToAction(nameof(Index), new { pharmacyId = existing.PharmacyId, companyId = existing.CompanyId });
                    }

                    existing.IsForbidden = true;
                    existing.IsActive = false;
                    TempData["SuccessMessage"] = "تم تحديث الدواء وهو الآن [قيد المراجعة] لمطابقته الأدوية المحظورة.";
                }
                // لا تقم بتعديل حالة الحظر للأدوية العادية
            }

            // تحديث باقي الخصائص
            existing.TradeNameAr = drug.TradeNameAr;
            existing.ScientificNameAr = drug.ScientificNameAr;
            existing.DescriptionAr = drug.DescriptionAr;
            existing.Price = drug.Price;
            existing.Currency = drug.Currency;
            existing.CategoryId = drug.CategoryId;
            existing.ManufacturerId = drug.ManufacturerId;
            existing.DrugCode = drug.DrugCode;
            existing.Strength = drug.Strength;
            existing.StrengthUnit = drug.StrengthUnit;
            existing.DrugFormAr = drug.DrugFormAr;
            existing.DosageForm = drug.DosageForm;
            existing.IndicationsAr = drug.IndicationsAr;
            existing.WarningsAr = drug.WarningsAr;
            existing.WarningsAr = drug.WarningsAr ?? drug.WarningsAr;
            existing.ContraindicationsAr = drug.ContraindicationsAr;
            existing.ContraindicationsAr = drug.ContraindicationsAr ?? drug.ContraindicationsAr;
            existing.SideEffectsAr = drug.SideEffectsAr;
            existing.SideEffectsAr = drug.SideEffectsAr ?? drug.SideEffectsAr;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = _userManager.GetUserId(User);

            _unitOfWork.Drugs.Update(existing);
            await _unitOfWork.CompleteAsync();

            if (TempData["SuccessMessage"] == null)
                TempData["SuccessMessage"] = "تم تحديث الدواء بنجاح!";
                
            return RedirectToAction(nameof(Index), new { pharmacyId = existing.PharmacyId, companyId = existing.CompanyId });
        }

        await PopulateDrugSelectListsAsync();
        return View(drug);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(id);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);
        
        // Ownership check
        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId != profile?.PharmacyId && drug.CompanyId != profile?.CompanyId)
                return Forbid();
        }

        // 1. Delete Drug Alternatives to avoid FK clash
        var alternatives = await _unitOfWork.DrugAlternatives.GetAllAsync();
        var drugAlts = alternatives.Where(a => a.DrugId == id || a.AlternativeDrugId == id).ToList();
        foreach (var alt in drugAlts)
        {
            _unitOfWork.DrugAlternatives.Delete(alt);
        }

        // 2. Delete inventory records
        var inventories = await _unitOfWork.Inventories.GetAllAsync();
        var drugInv = inventories.Where(i => i.DrugId == id).ToList();
        foreach(var inv in drugInv)
        {
            _unitOfWork.Inventories.Delete(inv);
        }

        // 3. Delete Main Image
        if (!string.IsNullOrEmpty(drug.MainImage))
        {
            var imagePath = Path.Combine(_env.WebRootPath, drug.MainImage.TrimStart('/'));
            if (System.IO.File.Exists(imagePath)) try { System.IO.File.Delete(imagePath); } catch { }
        }

        _unitOfWork.Drugs.Delete(drug);
        await _unitOfWork.CompleteAsync();

        TempData["SuccessMessage"] = "تم حذف الدواء بنجاح!";
        return RedirectToAction(nameof(Index), new { pharmacyId = drug.PharmacyId, companyId = drug.CompanyId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(id);
        if (drug == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (!User.IsInRole("Admin"))
        {
            if (drug.PharmacyId.HasValue && drug.PharmacyId != profile?.PharmacyId) return Forbid();
            if (drug.CompanyId.HasValue && drug.CompanyId != profile?.CompanyId) return Forbid();
        }

        drug.IsActive = !drug.IsActive;
        drug.UpdatedAt = DateTime.Now;

        _unitOfWork.Drugs.Update(drug);
        await _unitOfWork.CompleteAsync();

        return RedirectToAction(nameof(Index), new { pharmacyId = drug.PharmacyId, companyId = drug.CompanyId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ToggleForbidden(int id)
    {
        var drug = await _unitOfWork.Drugs.GetByIdAsync(id);
        if (drug == null) return NotFound();

        drug.IsForbidden = !drug.IsForbidden;
        drug.UpdatedAt = DateTime.Now;
        drug.UpdatedBy = _userManager.GetUserId(User);

        _unitOfWork.Drugs.Update(drug);
        await _unitOfWork.CompleteAsync();

        TempData["SuccessMessage"] = $"تم {(drug.IsForbidden ? "حظر" : "إلغاء حظر")} الدواء بنجاح.";
        return RedirectToAction(nameof(Details), new { id = drug.Id });
    }

    [HttpGet]
    public IActionResult DownloadExcelTemplate()
{
    using (var workbook = new XLWorkbook())
    {
        var worksheet = workbook.Worksheets.Add("الأدوية");
        var currentRow = 1;

        // Header Row
        worksheet.Cell(currentRow, 1).Value = "الاسم التجاري عربي (TradeNameAr)";
        worksheet.Cell(currentRow, 2).Value = "الاسم التجاري إنجليزي (TradeNameEn)";
        worksheet.Cell(currentRow, 3).Value = "الاسم العلمي عربي (ScientificNameAr)";
        worksheet.Cell(currentRow, 4).Value = "الاسم العلمي إنجليزي (ScientificNameEn)";
        worksheet.Cell(currentRow, 5).Value = "السعر (Price)";
        worksheet.Cell(currentRow, 6).Value = "العملة (Currency)";
        worksheet.Cell(currentRow, 7).Value = "كود الدواء (DrugCode)";
        worksheet.Cell(currentRow, 8).Value = "التركيز (Strength)";
        worksheet.Cell(currentRow, 9).Value = "وحدة التركيز (StrengthUnit)";
        worksheet.Cell(currentRow, 10).Value = "شكل الدواء (DrugFormAr)";
        worksheet.Cell(currentRow, 11).Value = "البدائل (Alternatives)";

        // Style Header
        var headerRow = worksheet.Row(currentRow);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.AirForceBlue;
        headerRow.Style.Font.FontColor = XLColor.White;

        // Sample Data Row
        var sampleRow = 2;

        worksheet.Cell(sampleRow, 1).Value = "أدول";
        worksheet.Cell(sampleRow, 2).Value = "Adol";
        worksheet.Cell(sampleRow, 3).Value = "باراسيتامول";
        worksheet.Cell(sampleRow, 4).Value = "Paracetamol";
        worksheet.Cell(sampleRow, 5).Value = 550;
        worksheet.Cell(sampleRow, 6).Value = "YER";
        worksheet.Cell(sampleRow, 7).Value = "ADOL-500";
        worksheet.Cell(sampleRow, 8).Value = "500";
        worksheet.Cell(sampleRow, 9).Value = "mg";
        worksheet.Cell(sampleRow, 10).Value = "أقراص";
        worksheet.Cell(sampleRow, 11).Value = "Panadol, بنادول";

        worksheet.Columns().AdjustToContents();

        using (var stream = new MemoryStream())
        {
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            Response.Headers.Append(
                "Content-Disposition",
                "attachment; filename=Drugs_Import_Template.xlsx"
            );

            return File(content,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Drugs_Import_Template.xlsx");
        }
    }
}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportBulkExcel(IFormFile excelFile, int? pharmacyId, int? companyId)
    {
        var userId = _userManager.GetUserId(User);
        var profile = await EnsureUserProfileAsync(userId);

        if (pharmacyId == 0) pharmacyId = null;
        if (companyId == 0) companyId = null;

        // If not admin, force IDs to current user's profile IDs
        if (!User.IsInRole("Admin"))
        {
            if (profile != null)
            {
                // If they provided a specific ID, verify it matches
                if (pharmacyId.HasValue && pharmacyId != profile.PharmacyId) return Forbid();
                if (companyId.HasValue && companyId != profile.CompanyId) return Forbid();

                // If not provided, use profile defaults
                pharmacyId ??= profile.PharmacyId > 0 ? profile.PharmacyId : null;
                companyId ??= profile.CompanyId > 0 ? profile.CompanyId : null;
            }
            
            // If still no valid entity target, they can't upload
            if (!pharmacyId.HasValue && !companyId.HasValue) 
            {
                TempData["ErrorMessage"] = "ليس لديك صلاحية للإضافة لجهة محددة. يرجى التأكد من ارتباط حسابك بصيدلية أو شركة.";                return RedirectToAction(nameof(Index));
            }
        }

        if (excelFile == null || excelFile.Length == 0)
        {
            TempData["ErrorMessage"] = "يرجى اختيار ملف إكسل صحيح.";            return RedirectToAction(nameof(Index), new { pharmacyId, companyId });
        }

        int addedCount = 0;
        using (var stream = new MemoryStream())
        {
            await excelFile.CopyToAsync(stream);
            stream.Position = 0;
            using (var workbook = new XLWorkbook(stream))
            {
                var workSheet = workbook.Worksheet(1);
                var rows = workSheet.RangeUsed().RowsUsed().Skip(1); // Skip header row
                var existingDrugs = await _unitOfWork.Drugs.GetAllAsync();

                foreach (var row in rows)
                {
                    try
                    {
                        var rawTradeNameAr1 = row.Cell(1).GetValue<string>()?.Trim();
                        var rawTradeNameAr2 = row.Cell(2).GetValue<string>()?.Trim();
                        var rawScientificNameAr1 = row.Cell(3).GetValue<string>()?.Trim();
                        var rawScientificNameAr2 = row.Cell(4).GetValue<string>()?.Trim();
                        
                        // Use whichever is available, prioritizing the first
                        var effectiveTradeNameAr = !string.IsNullOrWhiteSpace(rawTradeNameAr1) ? rawTradeNameAr1 : rawTradeNameAr2;
                        var ScientificNameAr = !string.IsNullOrWhiteSpace(rawScientificNameAr1) ? rawScientificNameAr1 : rawScientificNameAr2;

                        if (string.IsNullOrWhiteSpace(effectiveTradeNameAr)) continue;

                        decimal.TryParse(row.Cell(5).GetValue<string>(), out decimal price);
                        var currency = row.Cell(6).GetValue<string>()?.Trim() ?? "YER";
                        var drugCode = row.Cell(7).GetValue<string>()?.Trim();
                        var strength = row.Cell(8).GetValue<string>()?.Trim();
                        var strengthUnit = row.Cell(9).GetValue<string>()?.Trim();
                        var drugFormAr = row.Cell(10).GetValue<string>()?.Trim();
                        var alternativesRaw = row.Cell(11).GetValue<string>()?.Trim();

                        var sysSettings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault();
                        bool isPharmacyManager = profile?.UserType == UserType.PharmacyManager;
                        bool isCompanyManager = profile?.UserType == UserType.CompanyManager;

                        bool isForbiddenByAi = false;
                        if ((isPharmacyManager || isCompanyManager) && sysSettings != null && sysSettings.EnableAiProhibitedCheck)
                        {
                            isForbiddenByAi = await _aiService.IsDrugForbiddenAsync(effectiveTradeNameAr, effectiveTradeNameAr, ScientificNameAr, ScientificNameAr);
                            
                            if (isForbiddenByAi)
                            {
                                bool isAllowedAdd = (isPharmacyManager && sysSettings.AllowPharmacyManagerForbiddenDrugAdd) || 
                                                    (isCompanyManager && sysSettings.AllowCompanyManagerForbiddenDrugAdd);

                                var actionTaken = (isAllowedAdd && sysSettings.AllowManagerOverrideRequest) ? "Pending" : "Blocked";

                                await _unitOfWork.ProhibitedDrugLogs.AddAsync(new ProhibitedDrugLog
                                {
                                    AttemptDate = DateTime.Now,
                                    AttemptedDrugNameAr = $"{effectiveTradeNameAr} ({ScientificNameAr}) (ط§ط³طھظٹط±ط§ط¯ ط¥ظƒط³ظ„)",
                                    ScientificNameAr = ScientificNameAr,
                                    AttemptedByUserId = userId,
                                    PharmacyId = pharmacyId,
                                    CompanyId = companyId,
                                    ReasonAr = "مطابقة تلقائية عبر الذكاء الاصطناعي (استيراد جماعي)",
                                    ActionTaken = actionTaken
                                });

                                await _notificationService.SendNotificationToAdminsAsync(
                                                "محاولة استيراد دواء محظور عبر إكسل",
                                                $"قام المستخدم {userId} بمحاولة استيراد الدواء '{effectiveTradeNameAr}'.",
                                                "ProhibitedDrugAttempt",
                                                null,
                                                "ProhibitedDrugs/Logs",
                                                null
);

                                if (!isAllowedAdd || !sysSettings.AllowManagerOverrideRequest)
                                {
                                    await _unitOfWork.CompleteAsync(); // Save log
                                    continue; // Skip adding this row completely
                                }
                            }
                        }

                        var existingDrug = existingDrugs.FirstOrDefault(d => 
                            d.PharmacyId == pharmacyId && d.CompanyId == companyId &&
                            ( (!string.IsNullOrWhiteSpace(effectiveTradeNameAr) && d.TradeNameAr.Equals(effectiveTradeNameAr, StringComparison.OrdinalIgnoreCase)) || 
                              (!string.IsNullOrWhiteSpace(effectiveTradeNameAr) && d.TradeNameAr == effectiveTradeNameAr) ||
                              (!string.IsNullOrWhiteSpace(drugCode) && d.DrugCode == drugCode))
                        );

                        Drug targetDrug;

                        if (existingDrug != null)
                        {
                            existingDrug.Price = price;
                            existingDrug.Currency = currency;
                            existingDrug.Strength = strength;
                            existingDrug.StrengthUnit = strengthUnit;
                            existingDrug.DrugFormAr = drugFormAr;
                            existingDrug.IsForbidden = isForbiddenByAi;
                            if (isForbiddenByAi) existingDrug.IsActive = false;
                            existingDrug.UpdatedAt = DateTime.Now;
                            existingDrug.UpdatedBy = userId;
                            
                            _unitOfWork.Drugs.Update(existingDrug);
                            targetDrug = existingDrug;
                        }
                        else
                        {
                            var newDrug = new Drug
                            {
                                TradeNameAr = effectiveTradeNameAr,
                                ScientificNameAr = ScientificNameAr,
                                Price = price,
                                Currency = currency,
                                DrugCode = drugCode,
                                Strength = strength,
                                StrengthUnit = strengthUnit,
                                DrugFormAr = drugFormAr,
                                PharmacyId = pharmacyId,
                                CompanyId = companyId,
                                IsForbidden = isForbiddenByAi,
                                IsActive = !isForbiddenByAi,
                                CreatedAt = DateTime.Now,
                                CreatedBy = userId
                            };
                            await _unitOfWork.Drugs.AddAsync(newDrug);
                            targetDrug = newDrug;
                            addedCount++;
                        }
                        
                        await _unitOfWork.CompleteAsync(); // Save to get ID

                        if (!string.IsNullOrWhiteSpace(alternativesRaw))
                        {
                            var altKeywords = alternativesRaw.Split(new[] { ",", "،" }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim());
                            int priority = 1;

                            var allAlternatives = await _unitOfWork.DrugAlternatives.GetAllAsync();
                            var currentAlternatives = allAlternatives.Where(a => a.DrugId == targetDrug.Id && a.AlternativeType == "ظ…ط¶ط§ظپ ط¹ط¨ط± ط§ظ„ط¥ظƒط³ظ„");
                            foreach (var oldAlt in currentAlternatives) {
                                _unitOfWork.DrugAlternatives.Delete(oldAlt);
                            }

                            // Refresh drugs to include the newly added one
                            var allDrugsForAlt = await _unitOfWork.Drugs.GetAllAsync();
                            foreach (var keyword in altKeywords)
                            {
                                var altDrug = allDrugsForAlt.FirstOrDefault(d => 
                                    (d.DrugCode != null && d.DrugCode.Equals(keyword, StringComparison.OrdinalIgnoreCase)) ||
                                    (d.TradeNameAr != null && d.TradeNameAr.Contains(keyword)) ||
                                    (d.TradeNameAr != null && d.TradeNameAr.Contains(keyword))
                                );

                                if (altDrug != null && altDrug.Id != targetDrug.Id)
                                {
                                    var drugAlternative = new DrugAlternative
                                    {
                                        DrugId = targetDrug.Id,
                                        AlternativeDrugId = altDrug.Id,
                                        Priority = priority++,
                                        AlternativeType = "مضاف عبر الإكسل",
                                        CreatedAt = DateTime.Now,
                                        CreatedBy = userId
                                    };
                                    await _unitOfWork.DrugAlternatives.AddAsync(drugAlternative);
                                }
                            }
                            await _unitOfWork.CompleteAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Error processing excel row {row.RowNumber()}");
                    }
                }
            }
        }

        TempData["SuccessMessage"] = $"تم استيراد {addedCount} دواء بنجاح!";
        return RedirectToAction(nameof(Index), new { pharmacyId, companyId });
    }
}
















