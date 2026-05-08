using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class SettingsController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    
    // Default settings keys
    private static readonly Dictionary<string, (string Label, string Category)> DefaultKeys = new()
    {
        ["SiteName"]          = ("اسم النظام", "عام"),
        ["SiteSubtitle"]      = ("الوصف المختصر", "عام"),
        ["ContactEmail"]      = ("البريد الإلكتروني للتواصل", "عام"),
        ["ContactPhone"]      = ("رقم الهاتف", "عام"),
        ["AdminUserId"]       = ("معرف حساب المدير العام", "نظام"),
        ["MaxPharmacies"]     = ("الحد الأقصى للصيدليات", "نظام"),
        ["MaxCompanies"]      = ("الحد الأقصى للشركات", "نظام"),
        ["AllowSelfRegistration"] = ("السماح بالتسجيل الذاتي", "أمان"),
        ["MaintenanceMode"]   = ("وضع الصيانة", "أمان"),
    };

    public SettingsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Only Admin can view the full system configuration page.
        // Non-admin managers will be redirected to the static data maintenance area.
        if (!User.IsInRole("Admin"))
        {
            return RedirectToAction(nameof(DrugCategories));
        }

        var configs = await _unitOfWork.SystemConfigurations.GetAllAsync();
        var dict = configs.ToDictionary(c => c.ConfigKey, c => c.ConfigValue);

        // Ensure all default keys exist
        foreach (var key in DefaultKeys.Keys)
        {
            if (!dict.ContainsKey(key))
                dict[key] = "";
        }

        ViewBag.DefaultKeys = DefaultKeys;
        return View(dict);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Dictionary<string, string> values)
    {
        var configs = await _unitOfWork.SystemConfigurations.GetAllAsync();
        var existing = configs.ToDictionary(c => c.ConfigKey, c => c);
        var userId = User.Identity?.Name ?? "system";

        foreach (var kv in values)
        {
            if (existing.TryGetValue(kv.Key, out var config))
            {
                config.ConfigValue = kv.Value ?? "";
                config.UpdatedAt = DateTime.Now;
                config.UpdatedBy = userId;
                _unitOfWork.SystemConfigurations.Update(config);
            }
            else
            {
                var label = DefaultKeys.TryGetValue(kv.Key, out var meta) ? meta.Label : kv.Key;
                await _unitOfWork.SystemConfigurations.AddAsync(new PharmacySystem.Domain.Entities.SystemConfiguration
                {
                    ConfigKey   = kv.Key,
                    ConfigValue = kv.Value ?? "",
                    Description = label,
                    Category    = DefaultKeys.TryGetValue(kv.Key, out var m2) ? m2.Category : "عام",
                    IsEditable  = true,
                    CreatedAt   = DateTime.Now
                });
            }
        }

        await _unitOfWork.CompleteAsync();
        TempData["Success"] = "تم حفظ الإعدادات بنجاح.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GlobalSettings()
    {
        var settings = (await _unitOfWork.SystemSettings.GetAllAsync()).FirstOrDefault();
        if (settings == null)
        {
            settings = new PharmacySystem.Domain.Entities.SystemSettings();
            await _unitOfWork.SystemSettings.AddAsync(settings);
            await _unitOfWork.CompleteAsync();
        }
        ViewBag.DrugCategories = await _unitOfWork.DrugCategories.GetAllAsync();
        ViewBag.Manufacturers = await _unitOfWork.Manufacturers.GetAllAsync();
        ViewBag.ForbiddenIngredients = await _unitOfWork.ForbiddenIngredients.GetAllAsync();
        ViewBag.SubscriptionPlans = (await _unitOfWork.SubscriptionPlans.GetAllAsync()).OrderBy(p => p.SortOrder).ToList();
        ViewBag.Currencies = await _unitOfWork.Currencies.GetAllAsync();

        return View(settings);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GlobalSettings(SystemSettings model, IFormFile? logoFile)
    {
        ModelState.Remove("LogoPath");
        if (!ModelState.IsValid)
            return View(model);

        var existing = await _unitOfWork.SystemSettings.GetByIdAsync(model.Id);
        if (existing == null) return NotFound();

        existing.SystemName = model.SystemName;
        existing.ContactEmail = model.ContactEmail;
        existing.ContactPhone = model.ContactPhone;
        existing.AddressAr = model.AddressAr;
        existing.FacebookUrl = model.FacebookUrl;
        existing.TwitterUrl = model.TwitterUrl;
        existing.InstagramUrl = model.InstagramUrl;
        existing.WhatsAppNumber = model.WhatsAppNumber;
        existing.AboutUsTextAr = model.AboutUsTextAr;
        existing.VisionAr = model.VisionAr;
        existing.MissionAr = model.MissionAr;
        existing.ValuesAr = model.ValuesAr;
        existing.SupportHours = model.SupportHours;
        existing.TermsAndConditionsAr = model.TermsAndConditionsAr;
        existing.EnableAiProhibitedCheck = model.EnableAiProhibitedCheck;
        existing.ProhibitedKeywords = model.ProhibitedKeywords;
        existing.AllowPharmacyManagerForbiddenDrugAdd = model.AllowPharmacyManagerForbiddenDrugAdd;
        existing.AllowCompanyManagerForbiddenDrugAdd = model.AllowCompanyManagerForbiddenDrugAdd;
        existing.AllowManagerOverrideRequest = model.AllowManagerOverrideRequest;
        existing.LastUpdatedAt = DateTime.Now;
        existing.LastUpdatedBy = User.Identity?.Name ?? "system";

        if (logoFile != null && logoFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(logoFile.FileName);
            var wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(wwwrootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
            
            var filePath = Path.Combine(uploadsFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await logoFile.CopyToAsync(stream);
            }
            existing.LogoPath = "/uploads/" + fileName;
        }

        _unitOfWork.SystemSettings.Update(existing);
        await _unitOfWork.CompleteAsync();

        TempData["Success"] = "تم حفظ الإعدادات العامة بنجاح.";
        return RedirectToAction(nameof(GlobalSettings));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> ProhibitedLogs()
    {
        var logs = (await _unitOfWork.ProhibitedDrugLogs.GetAllAsync())
            .OrderByDescending(x => x.AttemptDate)
            .ToList();

        var userProfiles = await _unitOfWork.UserProfiles.GetAllAsync();
        ViewBag.AttemptedByUserNames = userProfiles
            .Where(p => !string.IsNullOrEmpty(p.UserId))
            .ToDictionary(p => p.UserId!, p => string.IsNullOrEmpty(p.FullNameAr) ? p.UserId! : p.FullNameAr);

        return View(logs);
    }

    // Drug Categories Management
    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> DrugCategories()
    {
        var categories = await _unitOfWork.DrugCategories.GetAllAsync();
        return View("DrugCategories/Index", categories);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public IActionResult CreateDrugCategory()
    {
        return View("DrugCategories/Create");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDrugCategory(DrugCategory category)
    {
        if (ModelState.IsValid)
        {
            category.CreatedAt = DateTime.Now;
            category.CreatedBy = User.Identity?.Name ?? "system";
            await _unitOfWork.DrugCategories.AddAsync(category);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة الفئة بنجاح.";
            return RedirectToAction(nameof(DrugCategories));
        }
        return View("DrugCategories/Create", category);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> EditDrugCategory(int id)
    {
        var category = await _unitOfWork.DrugCategories.GetByIdAsync(id);
        if (category == null) return NotFound();
        return View("DrugCategories/Edit", category);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDrugCategory(DrugCategory category)
    {
        if (ModelState.IsValid)
        {
            category.UpdatedAt = DateTime.Now;
            category.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.DrugCategories.Update(category);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث الفئة بنجاح.";
            return RedirectToAction(nameof(DrugCategories));
        }
        return View("DrugCategories/Edit", category);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDrugCategory(int id)
    {
        var category = await _unitOfWork.DrugCategories.GetByIdAsync(id);
        if (category != null)
        {
            _unitOfWork.DrugCategories.Delete(category);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم حذف الفئة بنجاح.";
        }
        return RedirectToAction(nameof(DrugCategories));
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleDrugCategoryStatus(int id)
    {
        var category = await _unitOfWork.DrugCategories.GetByIdAsync(id);
        if (category != null)
        {
            category.IsActive = !category.IsActive;
            category.UpdatedAt = DateTime.Now;
            category.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.DrugCategories.Update(category);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = $"تم {(category.IsActive ? "تفعيل" : "إلغاء تفعيل")} الفئة بنجاح.";
        }
        return RedirectToAction(nameof(DrugCategories));
    }

    // Manufacturers Management
    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> Manufacturers()
    {
        var manufacturers = await _unitOfWork.Manufacturers.GetAllAsync();
        return View("Manufacturers/Index", manufacturers);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public IActionResult CreateManufacturer()
    {
        return View("Manufacturers/Create");
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateManufacturer(Manufacturer manufacturer)
    {
        if (ModelState.IsValid)
        {
            manufacturer.CreatedAt = DateTime.Now;
            manufacturer.CreatedBy = User.Identity?.Name ?? "system";
            await _unitOfWork.Manufacturers.AddAsync(manufacturer);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة المصنع بنجاح.";
            return RedirectToAction(nameof(Manufacturers));
        }
        return View("Manufacturers/Create", manufacturer);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> EditManufacturer(int id)
    {
        var manufacturer = await _unitOfWork.Manufacturers.GetByIdAsync(id);
        if (manufacturer == null) return NotFound();
        return View("Manufacturers/Edit", manufacturer);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditManufacturer(Manufacturer manufacturer)
    {
        if (ModelState.IsValid)
        {
            manufacturer.UpdatedAt = DateTime.Now;
            manufacturer.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.Manufacturers.Update(manufacturer);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث المصنع بنجاح.";
            return RedirectToAction(nameof(Manufacturers));
        }
        return View("Manufacturers/Edit", manufacturer);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteManufacturer(int id)
    {
        var manufacturer = await _unitOfWork.Manufacturers.GetByIdAsync(id);
        if (manufacturer != null)
        {
            _unitOfWork.Manufacturers.Delete(manufacturer);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم حذف المصنع بنجاح.";
        }
        return RedirectToAction(nameof(Manufacturers));
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleManufacturerStatus(int id)
    {
        var manufacturer = await _unitOfWork.Manufacturers.GetByIdAsync(id);
        if (manufacturer != null)
        {
            manufacturer.IsActive = !manufacturer.IsActive;
            manufacturer.UpdatedAt = DateTime.Now;
            manufacturer.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.Manufacturers.Update(manufacturer);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = $"تم {(manufacturer.IsActive ? "تفعيل" : "إلغاء تفعيل")} المصنع بنجاح.";
        }
        return RedirectToAction(nameof(Manufacturers));
    }

    // Forbidden Ingredients Management
    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> ForbiddenIngredients()
    {
        var ingredients = await _unitOfWork.ForbiddenIngredients.GetAllAsync();
        return View("ForbiddenIngredients/Index", ingredients);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public IActionResult CreateForbiddenIngredient()
    {
        return View("ForbiddenIngredients/Create");
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateForbiddenIngredient(ForbiddenIngredient ingredient)
    {
        if (ModelState.IsValid)
        {
            ingredient.CreatedAt = DateTime.Now;
            ingredient.CreatedBy = User.Identity?.Name ?? "system";
            await _unitOfWork.ForbiddenIngredients.AddAsync(ingredient);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة المكون الممنوع بنجاح.";
            return RedirectToAction(nameof(ForbiddenIngredients));
        }
        return View("ForbiddenIngredients/Create", ingredient);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpGet]
    public async Task<IActionResult> EditForbiddenIngredient(int id)
    {
        var ingredient = await _unitOfWork.ForbiddenIngredients.GetByIdAsync(id);
        if (ingredient == null) return NotFound();
        return View("ForbiddenIngredients/Edit", ingredient);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditForbiddenIngredient(ForbiddenIngredient ingredient)
    {
        if (ModelState.IsValid)
        {
            ingredient.UpdatedAt = DateTime.Now;
            ingredient.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.ForbiddenIngredients.Update(ingredient);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث المكون الممنوع بنجاح.";
            return RedirectToAction(nameof(ForbiddenIngredients));
        }
        return View("ForbiddenIngredients/Edit", ingredient);
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteForbiddenIngredient(int id)
    {
        var ingredient = await _unitOfWork.ForbiddenIngredients.GetByIdAsync(id);
        if (ingredient != null)
        {
            _unitOfWork.ForbiddenIngredients.Delete(ingredient);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم حذف المكون الممنوع بنجاح.";
        }
        return RedirectToAction(nameof(ForbiddenIngredients));
    }

    [Authorize(Roles = "Admin,PharmacyManager,CompanyManager")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleForbiddenIngredientStatus(int id)
    {
        var ingredient = await _unitOfWork.ForbiddenIngredients.GetByIdAsync(id);
        if (ingredient != null)
        {
            ingredient.IsActive = !ingredient.IsActive;
            ingredient.UpdatedAt = DateTime.Now;
            ingredient.UpdatedBy = User.Identity?.Name ?? "system";
            _unitOfWork.ForbiddenIngredients.Update(ingredient);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = $"تم {(ingredient.IsActive ? "تفعيل" : "إلغاء تفعيل")} المكون الممنوع بنجاح.";
        }
        return RedirectToAction(nameof(ForbiddenIngredients));
    }
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> SubscriptionPlans()
    {
        var plans = (await _unitOfWork.SubscriptionPlans.GetAllAsync()).OrderBy(p => p.SortOrder).ToList();
        return View("SubscriptionPlans/Index", plans);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult CreateSubscriptionPlan()
    {
        return View("SubscriptionPlans/Create", new SubscriptionPlan());
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSubscriptionPlan(SubscriptionPlan plan)
    {
        ModelState.Clear();
        if (string.IsNullOrWhiteSpace(plan.PlanNameAr)) ModelState.AddModelError("PlanName", "اسم الخطة مطلوب");
        if (string.IsNullOrWhiteSpace(plan.PlanNameAr)) ModelState.AddModelError("PlanNameAr", "الاسم بالعربية مطلوب");
        if (string.IsNullOrWhiteSpace(plan.PlanType)) ModelState.AddModelError("PlanType", "نوع الخطة مطلوب");

        if (ModelState.IsValid)
        {
            plan.CreatedAt = DateTime.Now;
            plan.CreatedBy = User.Identity?.Name ?? "admin";
            await _unitOfWork.SubscriptionPlans.AddAsync(plan);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة خطة الاشتراك بنجاح.";
            return RedirectToAction(nameof(SubscriptionPlans));
        }
        return View("SubscriptionPlans/Create", plan);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> EditSubscriptionPlan(int id)
    {
        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(id);
        if (plan == null) return NotFound();
        
        var currencies = await _unitOfWork.Currencies.GetAllAsync();
        ViewBag.Currencies = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(currencies, "CurrencyCode", "CurrencyNameAr", plan.CurrencyCode);
        
        return View("SubscriptionPlans/Edit", plan);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSubscriptionPlan(SubscriptionPlan plan)
    {
        var existing = await _unitOfWork.SubscriptionPlans.GetByIdAsync(plan.Id);
        if (existing == null) return NotFound();

        if (string.IsNullOrWhiteSpace(plan.PlanNameAr)) ModelState.AddModelError("PlanName", "اسم الخطة مطلوب");
        if (string.IsNullOrWhiteSpace(plan.PlanNameAr)) ModelState.AddModelError("PlanNameAr", "الاسم بالعربية مطلوب");

        if (ModelState.IsValid)
        {
            existing.PlanNameAr = plan.PlanNameAr;
            existing.PlanNameAr = plan.PlanNameAr;
            existing.PlanType = plan.PlanType;
            existing.DescriptionAr = plan.DescriptionAr;
            existing.DescriptionAr = plan.DescriptionAr;
            existing.MonthlyPrice = plan.MonthlyPrice;
            existing.YearlyPrice = plan.YearlyPrice;
            existing.SetupFee = plan.SetupFee;
            existing.CurrencyCode = plan.CurrencyCode;
            existing.DiscountPercentage = plan.DiscountPercentage;
            existing.IsPopular = plan.IsPopular;
            existing.SortOrder = plan.SortOrder;
            existing.MaxUsers = plan.MaxUsers;
            existing.MaxDrugs = plan.MaxDrugs;
            existing.MaxBranches = plan.MaxBranches;
            existing.MaxInventoryItems = plan.MaxInventoryItems;
            existing.MaxEmployees = plan.MaxEmployees;
            existing.HasAIDetection = plan.HasAIDetection;
            existing.HasAnalytics = plan.HasAnalytics;
            existing.HasBulkOperations = plan.HasBulkOperations;
            existing.HasApiAccess = plan.HasApiAccess;
            existing.HasPrioritySupport = plan.HasPrioritySupport;
            existing.IsVisible = plan.IsVisible;
            existing.IsActive = plan.IsActive;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = User.Identity?.Name ?? "admin";

            _unitOfWork.SubscriptionPlans.Update(existing);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث خطة الاشتراك بنجاح.";
            return RedirectToAction(nameof(SubscriptionPlans));
        }
        
        var currencies = await _unitOfWork.Currencies.GetAllAsync();
        ViewBag.Currencies = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(currencies, "CurrencyCode", "CurrencyNameAr", plan.CurrencyCode);
        return View("SubscriptionPlans/Edit", plan);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSubscriptionPlan(int id)
    {
        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(id);
        if (plan != null)
        {
            _unitOfWork.SubscriptionPlans.Delete(plan);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم حذف خطة الاشتراك بنجاح.";
        }
        return RedirectToAction(nameof(SubscriptionPlans));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSubscriptionPlanStatus(int id)
    {
        var plan = await _unitOfWork.SubscriptionPlans.GetByIdAsync(id);
        if (plan != null)
        {
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            _unitOfWork.SubscriptionPlans.Update(plan);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = $"تم {(plan.IsActive ? "تفعيل" : "إلغاء تفعيل")} الخطة بنجاح.";
        }
        return RedirectToAction(nameof(SubscriptionPlans));
    }

    // Currency Management
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Currencies()
    {
        var currencies = await _unitOfWork.Currencies.GetAllAsync();
        return View("Currencies/Index", currencies);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult CreateCurrency()
    {
        return View("Currencies/Create");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCurrency(Currency currency)
    {
        if (ModelState.IsValid)
        {
            currency.CreatedAt = DateTime.Now;
            currency.CreatedBy = User.Identity?.Name ?? "admin";
            await _unitOfWork.Currencies.AddAsync(currency);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة العملة بنجاح.";
            return RedirectToAction(nameof(Currencies));
        }
        return View("Currencies/Create", currency);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> EditCurrency(int id)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id);
        if (currency == null) return NotFound();
        return View("Currencies/Edit", currency);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCurrency(Currency currency)
    {
        if (ModelState.IsValid)
        {
            currency.UpdatedAt = DateTime.Now;
            currency.UpdatedBy = User.Identity?.Name ?? "admin";
            _unitOfWork.Currencies.Update(currency);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث العملة بنجاح.";
            return RedirectToAction(nameof(Currencies));
        }
        return View("Currencies/Edit", currency);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCurrency(int id)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id);
        if (currency != null)
        {
            _unitOfWork.Currencies.Delete(currency);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم حذف العملة بنجاح.";
        }
        return RedirectToAction(nameof(Currencies));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> DetailsCurrency(int id)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id);
        if (currency == null) return NotFound();
        return View("Currencies/Details", currency);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetDeleteCurrency(int id)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id);
        if (currency == null) return NotFound();
        return View("Currencies/Delete", currency);
    }

    [HttpGet]
    public IActionResult DownloadForbiddenIngredientsTemplate()
    {
        using (var workbook = new ClosedXML.Excel.XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Forbidden Ingredients");
            
            // Headers
            worksheet.Cell(1, 1).Value = "Ingredient Name (Arabic)";
            worksheet.Cell(1, 2).Value = "Ingredient Name (English)";
            worksheet.Cell(1, 3).Value = "Scientific Name";
            worksheet.Cell(1, 4).Value = "Reason (Arabic)";
            worksheet.Cell(1, 5).Value = "Reason (English)";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.LightBlue;

            // Sample
            worksheet.Cell(2, 1).Value = "ترامادول";
            worksheet.Cell(2, 2).Value = "Tramadol";
            worksheet.Cell(2, 3).Value = "Tramadol Hydrochloride";
            worksheet.Cell(2, 4).Value = "مادة مخدرة عالية الإدمان";
            worksheet.Cell(2, 5).Value = "Highly addictive narcotic";

            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                var content = stream.ToArray();
                return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ForbiddenIngredientsTemplate.xlsx");
            }
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportForbiddenIngredientsExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Error"] = "يرجى اختيار ملف إكسل صحيح.";
            return RedirectToAction(nameof(ForbiddenIngredients));
        }

        try
        {
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                using (var workbook = new ClosedXML.Excel.XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RowsUsed().Skip(1);
                    int added = 0;

                    var existing = await _unitOfWork.ForbiddenIngredients.GetAllAsync();

                    foreach (var row in rows)
                    {
                        var nameAr = row.Cell(1).GetValue<string>()?.Trim();
                        var nameEn = row.Cell(2).GetValue<string>()?.Trim();
                        var sciName = row.Cell(3).GetValue<string>()?.Trim();
                        var reasonAr = row.Cell(4).GetValue<string>()?.Trim();
                        var reasonEn = row.Cell(5).GetValue<string>()?.Trim();

                        if (string.IsNullOrEmpty(nameAr) && string.IsNullOrEmpty(nameEn)) continue;

                        // Check for duplicates
                        if (existing.Any(e => 
                            (string.Equals(e.IngredientNameAr, nameAr) && !string.IsNullOrEmpty(nameAr)) || 
                            (string.Equals(e.IngredientName, nameEn, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(nameEn))))
                        {
                            continue;
                        }

                        var ingredient = new ForbiddenIngredient
                        {
                            IngredientNameAr = nameAr,
                            IngredientName = nameEn ?? nameAr ?? "Unknown",
                            ScientificNameAr = sciName,
                            Reason = reasonEn ?? reasonAr ?? "Admin Import",
                            ReasonAr = reasonAr,
                            IsActive = true,
                            CreatedAt = DateTime.Now,
                            CreatedBy = User.Identity?.Name ?? "admin"
                        };

                        await _unitOfWork.ForbiddenIngredients.AddAsync(ingredient);
                        added++;
                    }

                    await _unitOfWork.CompleteAsync();
                    TempData["Success"] = $"تم استيراد {added} من المكونات الممنوعة بنجاح.";
                }
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "حدث خطأ أثناء معالجة الملف: " + ex.Message;
        }

        return RedirectToAction(nameof(ForbiddenIngredients));
    }
}






