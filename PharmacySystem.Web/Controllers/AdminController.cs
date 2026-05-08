using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IDrugService _drugService;
    private readonly ISubscriptionService _subscriptionService;

    public AdminController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, IDrugService drugService, ISubscriptionService subscriptionService)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _roleManager = roleManager;
        _drugService = drugService;
        _subscriptionService = subscriptionService;
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userWithRoles = new List<dynamic>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var isLockedOut = await _userManager.IsLockedOutAsync(user);
            userWithRoles.Add(new {
                user.Id,
                user.Email,
                user.UserName,
                Roles = roles,
                IsLockedOut = isLockedOut
            });
        }

        return View(userWithRoles);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserStatus(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin") || user.Email == "admin@pharmacy.com")
        {
            TempData["Error"] = "لا يمكن تعطيل حساب مسؤول النظام الأعلى.";
            return RedirectToAction(nameof(Users));
        }

        var isLockedOut = await _userManager.IsLockedOutAsync(user);
        if (isLockedOut)
        {
            await _userManager.SetLockoutEndDateAsync(user, null);
        }
        else
        {
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
        }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin") || user.Email == "admin@pharmacy.com")
        {
            TempData["Error"] = "لا يمكن حذف حساب مسؤول النظام الأعلى.";
            return RedirectToAction(nameof(Users));
        }

        var result = await _userManager.DeleteAsync(user);
        if (result.Succeeded)
        {
            TempData["Success"] = "تم حذف المستخدم بنجاح.";
        }
        else
        {
            TempData["Error"] = "فشل في حذف المستخدم.";
        }
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleRole(string userId, string role, int? entityId = null)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin") && role == "Admin")
        {
            TempData["Error"] = "لا يمكن تعديل صلاحيات مدير النظام حالياً.";
            return RedirectToAction(nameof(Users));
        }

        if (await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.RemoveFromRoleAsync(user, role);
            
            // Clean up linking
            if (role == "Pharmacy")
            {
                var p = (await _unitOfWork.Pharmacies.GetAllAsync()).FirstOrDefault(x => x.ManagerUserId == userId);
                if (p != null) { p.ManagerUserId = null; _unitOfWork.Pharmacies.Update(p); }
            }
            else if (role == "Company")
            {
                var c = (await _unitOfWork.Companies.GetAllAsync()).FirstOrDefault(x => x.ManagerUserId == userId);
                if (c != null) { c.ManagerUserId = null; _unitOfWork.Companies.Update(c); }
            }
        }
        else
        {
            // PROMOTION LOGIC
            // Ensure entity linking for managers
            if ((role == "Pharmacy" || role == "Company") && !entityId.HasValue)
            {
                TempData["Error"] = "يجب اختيار كيان لربطه بهذا المستخدم عند منحه صلاحيات المدير.";
                return RedirectToAction(nameof(Users));
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            await _userManager.AddToRoleAsync(user, role);
            
            if (entityId.HasValue)
            {
                var profile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
                if (profile == null)
                {
                    profile = new UserProfile { UserId = userId, FullNameAr = user.UserName ?? "مدير" };
                    await _unitOfWork.UserProfiles.AddAsync(profile);
                }

                if (role == "Pharmacy")
                {
                    var p = await _unitOfWork.Pharmacies.GetByIdAsync(entityId.Value);
                    if (p != null) { p.ManagerUserId = userId; _unitOfWork.Pharmacies.Update(p); }
                    profile.PharmacyId = entityId.Value;
                    profile.UserType = UserType.PharmacyManager;
                }
                else if (role == "Company")
                {
                    var c = await _unitOfWork.Companies.GetByIdAsync(entityId.Value);
                    if (c != null) { c.ManagerUserId = userId; _unitOfWork.Companies.Update(c); }
                    profile.CompanyId = entityId.Value;
                    profile.UserType = UserType.CompanyManager;
                }
                
                _unitOfWork.UserProfiles.Update(profile);
            }
        }

        await _unitOfWork.CompleteAsync();
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> GetEntitiesForRole(string role)
    {
        if (role == "Pharmacy")
        {
            var entities = await _unitOfWork.Pharmacies.GetAllAsync();
            return Json(entities.Where(e => e.ManagerUserId == null).Select(e => new { id = e.Id, name = e.PharmacyNameAr }));
        }
        else if (role == "Company")
        {
            var entities = await _unitOfWork.Companies.GetAllAsync();
            return Json(entities.Where(e => e.ManagerUserId == null).Select(e => new { id = e.Id, name = e.CompanyNameAr }));
        }
        return Json(new List<object>());
    }

    public async Task<IActionResult> Subscriptions()
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var companies = await _unitOfWork.Companies.GetAllAsync();
        var pharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
        
        ViewBag.CompanyNames = companies.ToDictionary(c => c.Id, c => c.CompanyNameAr);
        ViewBag.PharmacyNames = pharmacies.ToDictionary(p => p.Id, p => p.PharmacyNameAr);

        return View(subscriptions.OrderByDescending(s => s.CreatedAt));
    }

    public async Task<IActionResult> Payments()
    {
        var payments = await _unitOfWork.Payments.GetAllAsync();
        return View(payments.OrderByDescending(p => p.CreatedAt));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RenewSubscription(int id, string period)
    {
        var subscription = await _unitOfWork.Subscriptions.GetByIdAsync(id);
        if (subscription == null) return NotFound();

        var startDate = subscription.EndDate > DateTime.Now ? subscription.EndDate : DateTime.Now;
        var endDate = period == "Yearly" ? startDate.AddYears(1) : startDate.AddMonths(1);
        
        subscription.StartDate = startDate;
        subscription.EndDate = endDate;
        subscription.Status = "Active";
        subscription.PeriodType = period;
        
        _unitOfWork.Subscriptions.Update(subscription);

        // Create Payment record
        var payment = new Payment
        {
            PaymentNumber = $"REN-{DateTime.Now.Ticks}",
            SubscriptionId = subscription.Id,
            SubscriberType = subscription.SubscriberType,
            PharmacyId = subscription.PharmacyId,
            CompanyId = subscription.CompanyId,
            Amount = subscription.Price, // Simple logic: same price as before
            TotalAmount = subscription.Price,
            PaymentDate = DateTime.Now,
            PaymentStatus = "Completed",
            PaymentMethod = "System",
            PeriodStart = startDate,
            PeriodEnd = endDate,
            PeriodType = period,
            CreatedAt = DateTime.Now
        };
        await _unitOfWork.Payments.AddAsync(payment);
        await _unitOfWork.CompleteAsync();

        TempData["Success"] = "تم تجديد الاشتراك بنجاح.";
        return RedirectToAction(nameof(Subscriptions));
    }

    public async Task<IActionResult> Dashboard()
    {
        var drugs = await _drugService.GetAllDrugsAsync();
        var pharmacies = await _unitOfWork.Pharmacies.GetAllAsync();
        var hostingRequests = await _unitOfWork.HostingRequests.GetAllAsync();
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var payments = await _unitOfWork.Payments.GetAllAsync();
        var renewalRequests = await _unitOfWork.SubscriptionRenewalRequests.GetAllAsync();

        ViewBag.TotalDrugs = drugs.Count();
        ViewBag.TotalPharmacies = pharmacies.Count();
        ViewBag.PendingRequestsCount = hostingRequests.Count(r => r.RequestStatus == "Pending");
        ViewBag.PendingRenewalsCount = renewalRequests.Count(r => r.Status == "Pending");
        ViewBag.ExpiredSubscriptionsCount = subscriptions.Count(s => s.EndDate < DateTime.Now && s.Status == "Active");
        ViewBag.TotalRevenue = payments.Sum(p => p.TotalAmount);
        
        ViewBag.ForbiddenDrugsCount = drugs.Count(d => d.IsForbidden);
        ViewBag.ExpiringSoonCount = drugs.Count(d => (d.ExpirationDate - DateTime.Now).TotalDays <= 30);
        
        ViewBag.ForbiddenDrugsList = drugs.Where(d => d.IsForbidden).ToList();
        ViewBag.ExpiringSoonList = drugs.Where(d => (d.ExpirationDate - DateTime.Now).TotalDays <= 30).ToList();

        // Chart Data
        ViewBag.CategoryLabels = drugs.GroupBy(d => d.CategoryNameAr ?? "General")
                                     .Select(g => g.Key).ToList();
        ViewBag.CategoryCounts = drugs.GroupBy(d => d.CategoryNameAr ?? "General")
                                     .Select(g => g.Count()).ToList();

        return View();
    }

    public async Task<IActionResult> Renewals()
    {
        var requests = await _subscriptionService.GetPendingRenewalRequestsAsync();
        return View(requests.OrderByDescending(r => r.CreatedAt).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRenewal(int requestId)
    {
        var adminId = _userManager.GetUserId(User);
        await _subscriptionService.ApproveRenewalRequestAsync(requestId, adminId);
        TempData["Success"] = "تمت الموافقة على تجديد الاشتراك وتفعيله بنجاح.";
        return RedirectToAction(nameof(Renewals));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectRenewal(int requestId, string reason)
    {
        var adminId = _userManager.GetUserId(User);
        await _subscriptionService.RejectRenewalRequestAsync(requestId, reason, adminId);
        TempData["Success"] = "تم رفض طلب التجديد وإشعار المستخدم.";
        return RedirectToAction(nameof(Renewals));
    }

    #region Subscription Plans Management
    public async Task<IActionResult> Plans()
    {
        var plans = await _unitOfWork.SubscriptionPlans.GetAllAsync();
        return View(plans.OrderBy(p => p.SortOrder).ToList());
    }

    [HttpGet]
    public async Task<IActionResult> CreatePlan()
    {
        ViewBag.Currencies = await _unitOfWork.Currencies.GetAllAsync();
        return View(new SubscriptionPlan { IsActive = true, IsVisible = true, CurrencyCode = "SAR" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreatePlan(SubscriptionPlan plan)
    {
        if (ModelState.IsValid)
        {
            plan.CreatedAt = DateTime.Now;
            plan.CreatedBy = _userManager.GetUserId(User);
            await _unitOfWork.SubscriptionPlans.AddAsync(plan);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم إضافة الخطة بنجاح.";
            return RedirectToAction(nameof(Plans));
        }
        return View(plan);
    }

    [HttpGet]
    public IActionResult EditPlan(int id)
    {
        return RedirectToAction("EditSubscriptionPlan", "Settings", new { id = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPlan(SubscriptionPlan plan)
    {
        if (ModelState.IsValid)
        {
            var existing = await _unitOfWork.SubscriptionPlans.GetByIdAsync(plan.Id);
            if (existing == null) return NotFound();

            existing.PlanNameAr = plan.PlanNameAr;
            existing.PlanType = plan.PlanType;
            existing.MonthlyPrice = plan.MonthlyPrice;
            existing.YearlyPrice = plan.YearlyPrice;
            existing.CurrencyCode = plan.CurrencyCode;
            existing.MaxUsers = plan.MaxUsers;
            existing.MaxDrugs = plan.MaxDrugs;
            existing.MaxBranches = plan.MaxBranches;
            existing.MaxInventoryItems = plan.MaxInventoryItems;
            existing.MaxEmployees = plan.MaxEmployees;
            existing.IsActive = plan.IsActive;
            existing.IsVisible = plan.IsVisible;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = _userManager.GetUserId(User);

            _unitOfWork.SubscriptionPlans.Update(existing);
            await _unitOfWork.CompleteAsync();
            TempData["Success"] = "تم تحديث الخطة بنجاح.";
            return RedirectToAction(nameof(Plans));
        }
        return View(plan);
    }
    #endregion

    #region Feedbacks & Moderation
    public async Task<IActionResult> Feedbacks()
    {
        var feedbacks = await _unitOfWork.Feedbacks.GetAllAsync();
        return View(feedbacks.OrderByDescending(f => f.CreatedAt).ToList());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFeedback(int id)
    {
        var feedback = await _unitOfWork.Feedbacks.GetByIdAsync(id);
        if (feedback == null) return NotFound();
        _unitOfWork.Feedbacks.Delete(feedback);
        await _unitOfWork.CompleteAsync();
        TempData["Success"] = "تم حذف التعليق بنجاح.";
        return RedirectToAction(nameof(Feedbacks));
    }
    #endregion


    public async Task<IActionResult> SaaSManagement()
    {
        var subscriptions = await _unitOfWork.Subscriptions.GetAllAsync();
        var pharms = await _unitOfWork.Pharmacies.GetAllAsync();
        var comps = await _unitOfWork.Companies.GetAllAsync();
        var plans = await _unitOfWork.SubscriptionPlans.GetAllAsync();
        var renewals = await _unitOfWork.SubscriptionRenewalRequests.GetAllAsync();
        var payments = await _unitOfWork.Payments.GetAllAsync();

        ViewBag.Subscriptions = (from s in subscriptions
                                join p in pharms on s.PharmacyId equals p.Id into pGroup
                                from p in pGroup.DefaultIfEmpty()
                                join c in comps on s.CompanyId equals c.Id into cGroup
                                from c in cGroup.DefaultIfEmpty()
                                select (object)new {
                                    s.Id,
                                    s.PlanNameAr,
                                    s.Status,
                                    s.EndDate,
                                    EntityName = p != null ? p.PharmacyNameAr : (c != null ? c.CompanyNameAr : "غير معروف")
                                }).ToList();

        ViewBag.Renewals = (from r in renewals
                           join p in pharms on r.PharmacyId equals p.Id into pGroup
                           from p in pGroup.DefaultIfEmpty()
                           join c in comps on r.CompanyId equals c.Id into cGroup
                           from c in cGroup.DefaultIfEmpty()
                           select (object)new {
                               r.Id,
                               PlanNameAr = r.RequestedPeriod,
                               r.Status, r.IsRead,
                               RequestedAt = r.CreatedAt,
                               EntityName = p != null ? p.PharmacyNameAr : (c != null ? c.CompanyNameAr : "غير معروف")
                           }).ToList();

        ViewBag.Payments = (from pay in payments
                           join s in subscriptions on pay.SubscriptionId equals s.Id
                           join p in pharms on s.PharmacyId equals p.Id into pGroup
                           from p in pGroup.DefaultIfEmpty()
                           join c in comps on s.CompanyId equals c.Id into cGroup
                           from c in cGroup.DefaultIfEmpty()
                           select (object)new {
                               pay.Id,
                               pay.Amount,
                               pay.PaymentDate,
                               Status = pay.PaymentStatus,
                               EntityName = p != null ? p.PharmacyNameAr : (c != null ? c.CompanyNameAr : "غير معروف")
                           }).ToList();

        ViewBag.Plans = plans.ToList();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CleanupOrphanedDrugs()
    {
        var drugs = await _unitOfWork.Drugs.GetAllAsync();
        var orphans = drugs.Where(d => d.PharmacyId == null && d.CompanyId == null).ToList();
        
        foreach (var drug in orphans)
        {
            _unitOfWork.Drugs.Delete(drug);
        }
        
        await _unitOfWork.CompleteAsync();
        TempData["Success"] = $"تم حذف {orphans.Count} أدوية غير مرتبطة بنجاح.";
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRenewalAsRead(int id)
    {
        await _subscriptionService.MarkRenewalRequestAsReadAsync(id);
        return Ok();
    }
}
