using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;

namespace PharmacySystem.Web.Controllers;

public class HostingController : Controller
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IPharmacyService _pharmacyService;
    private readonly ICompanyService _companyService;
    private readonly UserManager<IdentityUser> _userManager;

    public HostingController(ISubscriptionService subscriptionService, IPharmacyService pharmacyService, ICompanyService companyService, UserManager<IdentityUser> userManager)
    {
        _subscriptionService = subscriptionService;
        _pharmacyService = pharmacyService;
        _companyService = companyService;
        _userManager = userManager;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
    // var pendingCount = await UnitOfWork.HostingRequests.CountAsync(r => r.RequestStatus == "Pending");
    // ViewBag.PendingHostingCount = pendingCount;
        var requests = await _subscriptionService.GetPendingRequestsAsync();
        return View(requests);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> RequestHosting()
    {
        var plans = await _subscriptionService.GetPlansAsync();
        ViewBag.Plans = plans;
        return View();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> SubmitRequest(HostingRequestDto dto)
    {
        var plans = await _subscriptionService.GetPlansAsync();
        ViewBag.Plans = plans;

        if (!ModelState.IsValid)
        {
            return View("RequestHosting", dto);
        }

        var user = await _userManager.GetUserAsync(User);
        dto.UserId = user?.Id;
        dto.RequesterEmail = user?.Email ?? User.Identity?.Name ?? "unknown";
        if (string.IsNullOrEmpty(dto.RequesterName)) dto.RequesterName = user?.UserName ?? "مستخدم جديد";

        await _subscriptionService.SubmitHostingRequestAsync(dto);
        TempData["Success"] = "تم تقديم طلبك بنجاح. يمكنك تتبع حالة الطلب من قائمة طلباتي.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize]
    public async Task<IActionResult> MyRequests()
    {
        var userId = _userManager.GetUserId(User);
        var hostingRequests = await _subscriptionService.GetRequestsByUserAsync(userId);
        var renewalRequests = await _subscriptionService.GetRenewalRequestsByUserAsync(userId);
        
        ViewBag.RenewalRequests = renewalRequests;
        return View(hostingRequests);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelRequest(int id)
    {
        var userId = _userManager.GetUserId(User);
        await _subscriptionService.CancelRequestAsync(id, userId);
        TempData["Success"] = "تم إلغاء الطلب بنجاح.";
        return RedirectToAction(nameof(MyRequests));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var adminId = _userManager.GetUserId(User);
        
        var requests = await _subscriptionService.GetPendingRequestsAsync();
        var request = requests.FirstOrDefault(r => r.Id == id);
        if (request == null) return NotFound();

        if (string.IsNullOrEmpty(request.UserId))
        {
            TempData["Error"] = "هذا الطلب غير مرتبط بحساب مستخدم.";
            return RedirectToAction("Dashboard");
        }

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            TempData["Error"] = "المستخدم المرتبط غير موجود.";
            return RedirectToAction("Dashboard");
        }

        await _subscriptionService.ApproveRequestAsync(id, adminId, user.Id);
        await _userManager.AddToRoleAsync(user, request.RequestType);
        
        TempData["Success"] = $"تمت الموافقة على الطلب لـ {request.RequesterEmail}.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string reason)
    {
        var adminId = _userManager.GetUserId(User);
        await _subscriptionService.RejectRequestAsync(id, reason, adminId);
        TempData["Error"] = "تم رفض الطلب.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StopPharmacy(int id)
    {
        await _pharmacyService.TogglePharmacyStatusAsync(id, false);
        TempData["Success"] = "تم إيقاف الصيدلية بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivatePharmacy(int id)
    {
        await _pharmacyService.TogglePharmacyStatusAsync(id, true);
        TempData["Success"] = "تم تنشيط الصيدلية بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePharmacy(int id)
    {
        await _pharmacyService.DeletePharmacyAsync(id);
        TempData["Success"] = "تم حذف الصيدلية بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StopCompany(int id)
    {
        await _companyService.ToggleCompanyStatusAsync(id, false);
        TempData["Success"] = "تم إيقاف الشركة بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateCompany(int id)
    {
        await _companyService.ToggleCompanyStatusAsync(id, true);
        TempData["Success"] = "تم تنشيط الشركة بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        await _companyService.DeleteCompanyAsync(id);
        TempData["Success"] = "تم حذف الشركة بنجاح.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _subscriptionService.MarkRequestAsReadAsync(id);
        return Ok();
    }
}
