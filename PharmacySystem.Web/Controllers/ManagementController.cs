using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Web.Controllers;

[Authorize(Roles = "Admin,Pharmacy,Company")]
public class ManagementController : Controller
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ISubscriptionService _subscriptionService;

    public ManagementController(IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager, ISubscriptionService subscriptionService)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _subscriptionService = subscriptionService;
    }

    public async Task<IActionResult> SubscriptionDashboard()
    {
        var userId = _userManager.GetUserId(User);
        var profile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        
        if (profile == null) return NotFound();

        Subscription? subscription = null;
        if (profile.PharmacyId.HasValue)
        {
            var subs = await _unitOfWork.Subscriptions.GetAllAsync();
            subscription = subs.Where(s => s.PharmacyId == profile.PharmacyId)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();
        }
        else if (profile.CompanyId.HasValue)
        {
            var subs = await _unitOfWork.Subscriptions.GetAllAsync();
            subscription = subs.Where(s => s.CompanyId == profile.CompanyId)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();
        }

        var payments = await _unitOfWork.Payments.GetAllAsync();
        var myPayments = payments.Where(p => 
            (profile.PharmacyId.HasValue && p.PharmacyId == profile.PharmacyId) || 
            (profile.CompanyId.HasValue && p.CompanyId == profile.CompanyId))
            .OrderByDescending(p => p.CreatedAt)
            .ToList();

        var renewalRequests = await _unitOfWork.SubscriptionRenewalRequests.GetAllAsync();
        var myPendingRequest = renewalRequests.FirstOrDefault(r => 
            r.Status == "Pending" && 
            ((profile.PharmacyId.HasValue && r.PharmacyId == profile.PharmacyId) || 
             (profile.CompanyId.HasValue && r.CompanyId == profile.CompanyId)));

        ViewBag.Subscription = subscription;
        ViewBag.Payments = myPayments;
        ViewBag.PendingRenewal = myPendingRequest;

        var availablePlans = await _unitOfWork.SubscriptionPlans.GetAllAsync();
        ViewBag.AvailablePlans = availablePlans.ToList();

        if (profile.PharmacyId.HasValue)
        {
            var p = await _unitOfWork.Pharmacies.GetByIdAsync(profile.PharmacyId.Value);
            ViewBag.EntityName = p?.PharmacyNameAr ?? "Unknown";
        }
        else if (profile.CompanyId.HasValue)
        {
            var c = await _unitOfWork.Companies.GetByIdAsync(profile.CompanyId.Value);
            ViewBag.EntityName = c?.CompanyNameAr ?? "Unknown";
        }
        else
        {
            ViewBag.EntityName = "Unknown";
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RequestRenewal(int planId, string period)
    {
        var userId = _userManager.GetUserId(User);
        var profile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        if (profile == null) return NotFound();

        Subscription? subscription = null;
        if (profile.PharmacyId.HasValue)
        {
            var subs = await _unitOfWork.Subscriptions.GetAllAsync();
            subscription = subs.Where(s => s.PharmacyId == profile.PharmacyId)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();
        }
        else if (profile.CompanyId.HasValue)
        {
            var subs = await _unitOfWork.Subscriptions.GetAllAsync();
            subscription = subs.Where(s => s.CompanyId == profile.CompanyId)
                .OrderByDescending(s => s.EndDate)
                .FirstOrDefault();
        }

        if (subscription == null)
        {
            subscription = new Subscription
            {
                SubscriptionNumber = $"SUB-{DateTime.Now.Ticks}",
                SubscriberType = profile.PharmacyId.HasValue ? "Pharmacy" : "Company",
                PharmacyId = profile.PharmacyId,
                CompanyId = profile.CompanyId,
                PlanId = planId,
                PlanNameAr = "Pending Plan",
                PeriodType = period,
                StartDate = DateTime.Now,
                EndDate = period == "Yearly" ? DateTime.Now.AddYears(1) : DateTime.Now.AddMonths(1),
                Price = 0,
                TotalAmount = 0,
                Status = "PendingInitialPayment",
                CreatedAt = DateTime.Now
            };
            await _unitOfWork.Subscriptions.AddAsync(subscription);
            await _unitOfWork.CompleteAsync();
        }

        await _subscriptionService.SubmitRenewalRequestAsync(subscription.Id, planId, period, userId);

        TempData["Success"] = "تم إرسال طلب التجديد بنجاح. سيقوم المسؤول بمراجعته قريباً.";
        return RedirectToAction(nameof(SubscriptionDashboard));
    }
}
