using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace PharmacySystem.Web.ViewComponents;

public class NotificationCountViewComponent : ViewComponent
{
    private readonly INotificationService _notificationService;
    private readonly UserManager<IdentityUser> _userManager;

    public NotificationCountViewComponent(INotificationService notificationService, UserManager<IdentityUser> userManager)
    {
        _notificationService = notificationService;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (User.Identity?.IsAuthenticated != true) return Content("0");
        
        var userId = _userManager.GetUserId((System.Security.Claims.ClaimsPrincipal)User);
        var unreadCount = await _notificationService.GetUnreadCountAsync(userId!);
        
        return Content(unreadCount.ToString());
    }
}
