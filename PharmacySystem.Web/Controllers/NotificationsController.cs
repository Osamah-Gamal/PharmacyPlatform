using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.Interfaces;

namespace PharmacySystem.Web.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly INotificationService _notificationService;
    private readonly UserManager<IdentityUser> _userManager;

    public NotificationsController(INotificationService notificationService, UserManager<IdentityUser> userManager)
    {
        _notificationService = notificationService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var notifications = await _notificationService.GetUserNotificationsAsync(userId);
        
        // Load user requests for tracking
        // ViewBag.UserRequests = requests ?? new List<object>();
        
        return View(notifications);
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _notificationService.MarkAsReadAsync(id);
        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = _userManager.GetUserId(User);
        await _notificationService.MarkAllAsReadAsync(userId);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _notificationService.DeleteNotificationAsync(id);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GoToAction(int id)
    {
        var notification = await _notificationService.GetNotificationByIdAsync(id);
        if (notification != null)
        {
            await _notificationService.MarkAsReadAsync(id);
            if (!string.IsNullOrEmpty(notification.ActionUrl))
            {
                return Redirect(notification.ActionUrl);
            }
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = _userManager.GetUserId(User);
        var count = await _notificationService.GetUnreadCountAsync(userId);
        return Json(new { count });
    }
}
