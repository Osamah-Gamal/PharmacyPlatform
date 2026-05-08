using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace PharmacySystem.Web.ViewComponents;

public class MessageCountViewComponent : ViewComponent
{
    private readonly IChatService _chatService;
    private readonly UserManager<IdentityUser> _userManager;

    public MessageCountViewComponent(IChatService chatService, UserManager<IdentityUser> userManager)
    {
        _chatService = chatService;
        _userManager = userManager;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (User.Identity?.IsAuthenticated != true) return Content("0");
        
        var userId = _userManager.GetUserId((System.Security.Claims.ClaimsPrincipal)User);
        var unreadMessages = await _chatService.GetUnreadMessagesAsync(userId!);
        
        return Content(unreadMessages.Count().ToString());
    }
}
