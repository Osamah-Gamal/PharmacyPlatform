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
public class PharmacyController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public PharmacyController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _env = env;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var pharmacies = (await _unitOfWork.Pharmacies.GetAllAsync()).ToList();

        if (User.IsInRole("Admin"))
        {
            return View(pharmacies);
        }

        var userId = _userManager.GetUserId(User);
        if (userId == null) return View(pharmacies);

        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId); // Use GetByIdAsync as UserId is the key

        // Pharmacy managers should see all pharmacies they manage in a list
        if (User.IsInRole("Pharmacy"))
        {
            var myPharmacies = pharmacies.Where(p => p.ManagerUserId == userId || p.Id == userProfile?.PharmacyId).ToList();
            return View(myPharmacies);
        }

        // Anyone else can view the list of active pharmacies (public browsing)
        return View(pharmacies.Where(p => p.IsActive).ToList());
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy == null) return NotFound();

        // جلب جميع أدوية الصيدلية
        var allDrugs = await _unitOfWork.Drugs.GetAllAsync();
        var pharmacyDrugs = allDrugs
            .Where(d => d.PharmacyId == id)
            .ToList();

        if (!User.IsInRole("Admin"))
        {
            pharmacyDrugs = pharmacyDrugs.Where(d => !d.IsForbidden).ToList();
        }

        pharmacyDrugs = pharmacyDrugs.OrderByDescending(d => d.CreatedAt).ToList();

        // جلب معلومات إضافية عن الصيدلية
        var allProfiles = await _unitOfWork.PharmacyProfiles.GetAllAsync();
        var pharmacyProfile = allProfiles.FirstOrDefault(p => p.PharmacyId == id);

        // إذا لم يكن هناك بروفايل، قم بإنشاء واحد افتراضي
        if (pharmacyProfile == null)
        {
            pharmacyProfile = new PharmacyProfile
            {
                PharmacyId = pharmacy.Id,
                SubscriptionPlan = "Basic",
                MaxInventoryItems = 1000,
                MaxEmployees = 10,
                IsVerified = false
            };
            await _unitOfWork.PharmacyProfiles.AddAsync(pharmacyProfile);
            await _unitOfWork.CompleteAsync();
        }

        var allSubscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var subscriptions = allSubscriptions
            .Where(s => s.PharmacyId == id)
            .OrderByDescending(s => s.CreatedAt)
            .ToList();

        // التحقق من حالة المستخدم للرسائل
        var userId = _userManager.GetUserId(User);
        var userProfile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        var currentUserVerified = userProfile?.IsVerified == true;

        // التحقق من صلاحيات المستخدم
        var canManagePharmacy = User.IsInRole("Admin") ||
                               (User.IsInRole("Pharmacy") && (pharmacy.ManagerUserId == userId || userProfile?.PharmacyId == id));

        // العثور على مدير الصيدلية للرسائل
        var managerId = pharmacy.ManagerUserId;
        if (string.IsNullOrEmpty(managerId) && pharmacyProfile != null)
        {
            var manager = (await _unitOfWork.UserProfiles.GetAllAsync())
                .FirstOrDefault(u => u.PharmacyId == id && u.UserType == UserType.PharmacyManager);
            managerId = manager?.UserId;
        }

        ViewBag.PharmacyDrugs = pharmacyDrugs;
        ViewBag.PharmacyProfile = pharmacyProfile;
        ViewBag.PharmacySubscriptions = subscriptions;
        ViewBag.CanManagePharmacy = canManagePharmacy;
        ViewBag.CurrentUserVerified = currentUserVerified;
        ViewBag.ManagerId = managerId;

        // Interactive states
        var allRatings = await _unitOfWork.UserRatings.GetAllAsync();
        var pharmacyRatings = allRatings
            .Where(r => r.EntityType == PharmacySystem.Domain.Enums.EntityType.Pharmacy && r.EntityId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();

        // Manual join if navigation is not being tracked yet
        var profiles = await _unitOfWork.UserProfiles.GetAllAsync();
        foreach (var r in pharmacyRatings)
        {
            r.UserProfile = profiles.FirstOrDefault(p => p.UserId == r.UserId);
        }

        ViewBag.PharmacyRatings = pharmacyRatings;
        ViewBag.AverageRating = pharmacyRatings.Any() ? Math.Round(pharmacyRatings.Average(r => r.Score), 1) : 0;
        ViewBag.RatersCount = pharmacyRatings.Count;

        if (userId != null)
        {
            var fav = await _unitOfWork.UserFavorites.GetAllAsync();
            ViewBag.IsFavorite = fav.Any(f => f.UserId == userId && f.EntityType == PharmacySystem.Domain.Enums.EntityType.Pharmacy && f.EntityId == id);
            ViewBag.UserRating = pharmacyRatings.FirstOrDefault(r => r.UserId == userId)?.Score ?? 0;
        }

        return View(pharmacy);
    }

    public IActionResult Create() 
    {
        if (!User.IsInRole("Admin")) return Forbid();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pharmacy pharmacy, IFormFile? logoFile)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        
        ModelState.Clear();
        if (string.IsNullOrWhiteSpace(pharmacy.PharmacyNameAr)) ModelState.AddModelError("PharmacyNameAr", "اسم الصيدلية مطلوب");
        if (string.IsNullOrWhiteSpace(pharmacy.CityAr)) ModelState.AddModelError("CityAr", "المدينة مطلوبة");
        if (string.IsNullOrWhiteSpace(pharmacy.AddressAr)) ModelState.AddModelError("AddressAr", "العنوان مطلوب");
        if (string.IsNullOrWhiteSpace(pharmacy.Phone)) ModelState.AddModelError("Phone", "رقم الهاتف مطلوب");

        if (ModelState.IsValid)
        {
            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "pharmacies");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(logoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }
                pharmacy.Logo = "/uploads/pharmacies/" + uniqueFileName;
            }

            pharmacy.CreatedAt = DateTime.Now;
            pharmacy.Status = "Active";
            pharmacy.IsActive = true;
            await _unitOfWork.Pharmacies.AddAsync(pharmacy);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pharmacy);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy == null) return NotFound();

        // Strict Manager Security Check
        var userId = _userManager.GetUserId(User);
        var canEdit = User.IsInRole("Admin") || pharmacy.ManagerUserId == userId;

        if (!canEdit)
        {
            return Forbid();
        }

        return View(pharmacy);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Pharmacy pharmacy, IFormFile? logoFile)
    {
        var existing = await _unitOfWork.Pharmacies.GetByIdAsync(pharmacy.Id);
        if (existing == null) return NotFound();

        // Strict Manager Security Check
        var userId = _userManager.GetUserId(User);
        var canEdit = User.IsInRole("Admin") || existing.ManagerUserId == userId;

        if (!canEdit)
        {
            return Forbid();
        }

        ModelState.Clear();
        if (string.IsNullOrWhiteSpace(pharmacy.PharmacyNameAr)) ModelState.AddModelError("PharmacyNameAr", "اسم الصيدلية مطلوب");
        if (string.IsNullOrWhiteSpace(pharmacy.CityAr)) ModelState.AddModelError("CityAr", "المدينة مطلوبة");
        if (string.IsNullOrWhiteSpace(pharmacy.AddressAr)) ModelState.AddModelError("AddressAr", "العنوان مطلوب");
        if (string.IsNullOrWhiteSpace(pharmacy.Phone)) ModelState.AddModelError("Phone", "رقم الهاتف مطلوب");

        if (ModelState.IsValid)
        {
            if (logoFile != null && logoFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "pharmacies");
                Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(logoFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }
                existing.Logo = "/uploads/pharmacies/" + uniqueFileName;
            }

            existing.PharmacyNameAr = pharmacy.PharmacyNameAr;
            existing.LicenseNumber = pharmacy.LicenseNumber;
            existing.CountryAr = pharmacy.CountryAr ?? existing.CountryAr;
            existing.CityAr = pharmacy.CityAr;
            existing.District = pharmacy.District;
            existing.AddressAr = pharmacy.AddressAr;
            existing.Phone = pharmacy.Phone;
            existing.Phone2 = pharmacy.Phone2;
            existing.Email = pharmacy.Email;
            existing.OpeningTime = pharmacy.OpeningTime;
            existing.ClosingTime = pharmacy.ClosingTime;
            existing.HasDelivery = pharmacy.HasDelivery;
            existing.DeliveryRadius = pharmacy.DeliveryRadius;
            existing.UpdatedAt = DateTime.Now;
            
            _unitOfWork.Pharmacies.Update(existing);
            await _unitOfWork.CompleteAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(pharmacy);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy == null) return NotFound();

        // Strict Manager Security Check
        var userId = _userManager.GetUserId(User);
        var canManage = User.IsInRole("Admin") || pharmacy.ManagerUserId == userId;

        if (!canManage)
        {
            return Forbid();
        }

        pharmacy.IsActive = !pharmacy.IsActive;
        pharmacy.Status = pharmacy.IsActive ? "Active" : "Inactive";
        pharmacy.UpdatedAt = DateTime.Now;

        _unitOfWork.Pharmacies.Update(pharmacy);
        await _unitOfWork.CompleteAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var pharmacy = await _unitOfWork.Pharmacies.GetByIdAsync(id);
        if (pharmacy == null) return NotFound();

        // 1. Delete all drugs belonging to this pharmacy
        var drugs = (await _unitOfWork.Drugs.GetAllAsync()).Where(d => d.PharmacyId == id).ToList();
        foreach (var drug in drugs)
            _unitOfWork.Drugs.Delete(drug);

        // 2. Delete all subscriptions (and their payments)
        var subscriptions = (await _unitOfWork.Subscriptions.GetAllAsync()).Where(s => s.PharmacyId == id).ToList();
        foreach (var sub in subscriptions)
        {
            var payments = (await _unitOfWork.Payments.GetAllAsync()).Where(p => p.SubscriptionId == sub.Id).ToList();
            foreach (var payment in payments)
                _unitOfWork.Payments.Delete(payment);
            _unitOfWork.Subscriptions.Delete(sub);
        }

        // 3. Delete all inventory items
        var inventories = (await _unitOfWork.Inventories.GetByPharmacyIdAsync(id)).ToList();
        foreach (var inv in inventories)
            _unitOfWork.Inventories.Delete(inv);

        // 4. Delete pharmacy profiles
        var profiles = (await _unitOfWork.PharmacyProfiles.GetAllAsync()).Where(p => p.PharmacyId == id).ToList();
        foreach (var profile in profiles)
            _unitOfWork.PharmacyProfiles.Delete(profile);

        // 5. Unlink users from this pharmacy
        var users = (await _unitOfWork.UserProfiles.GetAllAsync()).Where(u => u.PharmacyId == id).ToList();
        foreach (var user in users)
        {
            user.PharmacyId = null;
            _unitOfWork.UserProfiles.Update(user);
        }

        await _unitOfWork.CompleteAsync();

        // 6. Hard delete the pharmacy and its logo file
        if (!string.IsNullOrEmpty(pharmacy.Logo))
        {
            var logoPath = Path.Combine(_env.WebRootPath, pharmacy.Logo.TrimStart('/'));
            if (System.IO.File.Exists(logoPath))
            {
                try { System.IO.File.Delete(logoPath); } catch { }
            }
        }
        _unitOfWork.Pharmacies.Delete(pharmacy);
        await _unitOfWork.CompleteAsync();

        TempData["Success"] = "تم حذف الصيدلية وجميع بياناتها المرتبطة بنجاح.";
        return RedirectToAction(nameof(Index));
    }
}

