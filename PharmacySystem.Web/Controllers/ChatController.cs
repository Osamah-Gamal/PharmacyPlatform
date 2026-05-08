using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Web.Controllers;

public class ConversationDto
{
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public string LastMessage { get; set; } = string.Empty;
    public DateTime LastSentAt { get; set; }
    public int UnreadCount { get; set; }
}

[Authorize]
public class ChatController : Controller
{
    private readonly IChatService _chatService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<IdentityUser> _userManager;

    public ChatController(IChatService chatService, IUnitOfWork unitOfWork, UserManager<IdentityUser> userManager)
    {
        _chatService = chatService;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? receiverId)
    {
        var currentUserId = _userManager.GetUserId(User);
        
        // Fetch all messages for the current user to build the conversation list
        var allMessages = await _unitOfWork.ChatMessages.GetAllAsync();
        var userMessages = allMessages.Where(m => m.SenderId == currentUserId || m.ReceiverId == currentUserId);

        var profiles = await _unitOfWork.UserProfiles.GetAllAsync();
        var currentUserProfile = profiles.FirstOrDefault(p => p.UserId == currentUserId);

        var conversations = new List<ConversationDto>();
        foreach (var group in userMessages.GroupBy(m => m.SenderId == currentUserId ? m.ReceiverId : m.SenderId))
        {
            var otherUserId = group.Key;
            var profile = profiles.FirstOrDefault(p => p.UserId == otherUserId);
            string userName = profile?.FullNameAr;
            if (string.IsNullOrEmpty(userName))
            {
                var user = await _userManager.FindByIdAsync(otherUserId);
                userName = user?.UserName ?? otherUserId;
            }
            if (!string.IsNullOrEmpty(userName) && (Guid.TryParse(userName, out _) || userName.Contains("@")))
            {
                userName = "مستخدم النظام";
            }
            conversations.Add(new ConversationDto {
                UserId = otherUserId,
                UserName = userName,
                ProfilePicture = profile?.ProfilePicture,
                LastMessage = group.OrderByDescending(m => m.Timestamp).First().Content,
                LastSentAt = group.OrderByDescending(m => m.Timestamp).First().Timestamp,
                UnreadCount = group.Count(m => m.ReceiverId == currentUserId && !m.IsRead)
            });
        }

        conversations = conversations.OrderByDescending(c => c.UnreadCount > 0).ThenByDescending(c => c.LastSentAt).ToList();

        // Display names instead of raw IDs
        string receiverName = receiverId;
        string receiverAvatar = null;
        if (!string.IsNullOrEmpty(receiverId))
        {
            var receiverProfile = profiles.FirstOrDefault(p => p.UserId == receiverId);
            receiverName = receiverProfile?.FullNameAr;
            receiverAvatar = receiverProfile?.ProfilePicture;
            if (string.IsNullOrEmpty(receiverName))
            {
                var user = await _userManager.FindByIdAsync(receiverId);
                receiverName = user?.UserName ?? receiverId;
            }
            if (!string.IsNullOrEmpty(receiverName) && (Guid.TryParse(receiverName, out _) || receiverName.Contains("@")))
            {
                receiverName = "مستخدم النظام";
            }
        }
        ViewBag.CurrentUserId = currentUserId;
        ViewBag.CurrentUserAvatar = currentUserProfile?.ProfilePicture;
        ViewBag.ReceiverId = receiverId;
        ViewBag.ReceiverName = receiverName;
        ViewBag.ReceiverAvatar = receiverAvatar;
        ViewBag.Conversations = conversations;

        if (!string.IsNullOrEmpty(receiverId))
        {
            var history = await _chatService.GetChatHistoryAsync(currentUserId, receiverId);

            // Mark incoming messages as read when viewing the conversation
            foreach (var msg in history.Where(m => m.ReceiverId == currentUserId && !m.IsRead))
            {
                await _chatService.MarkAsReadAsync(msg.Id);
            }

            // Immediately reflect it in the conversation list to clear the bold notification
            var convToClear = conversations.FirstOrDefault(c => c.UserId == receiverId);
            if (convToClear != null)
            {
                convToClear.UnreadCount = 0;
            }

            // Also mark notifications as read
            var notificationService = HttpContext.RequestServices.GetService(typeof(INotificationService)) as INotificationService;
            if (notificationService != null)
            {
                await notificationService.MarkChatNotificationsAsReadAsync(currentUserId, receiverId);
            }

            return View(history);
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = _userManager.GetUserId(User);
        var unread = await _chatService.GetUnreadMessagesAsync(userId);
        return Json(unread.Count());
    }

    [HttpGet]
    public async Task<IActionResult> StartWithAdmin()
    {
        // Find an admin user. In a real system, this would be a support queue.
        var admins = await _userManager.GetUsersInRoleAsync("Admin");
        var admin = admins.FirstOrDefault();
        if (admin == null) return RedirectToAction(nameof(Index));
        
        return RedirectToAction(nameof(Index), new { receiverId = admin.Id });
    }

    [HttpGet]
    public async Task<IActionResult> StartWithEntity(int id, string type)
    {
        string? managerId = null;
        if (type == "Pharmacy")
        {
            var p = await _unitOfWork.Pharmacies.GetByIdAsync(id);
            managerId = p?.ManagerUserId;
        }
        else if (type == "Company")
        {
            var c = await _unitOfWork.Companies.GetByIdAsync(id);
            managerId = c?.ManagerUserId;
        }

        if (string.IsNullOrEmpty(managerId))
        {
            TempData["Error"] = "هذا الكيان لا يملك حلقة وصل حالياً.";
            return RedirectToAction("Index", "Home");
        }

        return RedirectToAction(nameof(Index), new { receiverId = managerId });
    }
}

