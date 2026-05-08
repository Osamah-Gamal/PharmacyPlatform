using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Identity;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;
using PharmacySystem.Infrastructure.Hubs;

namespace PharmacySystem.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly UserManager<IdentityUser> _userManager;

    public NotificationService(IUnitOfWork unitOfWork, IHubContext<NotificationHub> hubContext, UserManager<IdentityUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _hubContext = hubContext;
        _userManager = userManager;
    }

    public async Task SendNotificationAsync(string userId, string title, string message, string? type = null, int? referenceId = null, string? referenceType = null, string? actionUrl = null, string? data = null)
    {
        // Ensure UserProfile exists
        var profile = await _unitOfWork.UserProfiles.GetByIdAsync(userId);
        if (profile == null)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                profile = new UserProfile { UserId = userId, FullNameAr = user.UserName ?? user.Email ?? "Unknown" };
                await _unitOfWork.UserProfiles.AddAsync(profile);
            }
        }

        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            NotificationType = type,
            ReferenceId = referenceId,
            ReferenceType = referenceType,
            ActionUrl = actionUrl,
            Data = data,
            CreatedAt = DateTime.Now,
            IsRead = false
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        await _unitOfWork.CompleteAsync();

        // Push via SignalR
        await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", new
        {
            notification.Id,
            notification.Title,
            notification.Message,
            notification.CreatedAt,
            notification.ActionUrl
        });
    }

    public async Task SendNotificationToAdminsAsync(string title, string message, string? type = null, int? referenceId = null, string? referenceType = null, string? actionUrl = null, string? data = null)
    {
        var admins = await _userManager.GetUsersInRoleAsync("Admin");
        foreach (var admin in admins)
        {
            await SendNotificationAsync(admin.Id, title, message, type, referenceId, referenceType, actionUrl, data);
        }
    }

    public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
    {
        var notifications = await _unitOfWork.Notifications.GetAllAsync();
        return notifications.Where(n => n.UserId == userId && !n.IsDeleted)
                            .OrderByDescending(n => n.CreatedAt);
    }

    public async Task<Notification?> GetNotificationByIdAsync(int id)
    {
        return await _unitOfWork.Notifications.GetByIdAsync(id);
    }

    public async Task<int> GetUnreadCountAsync(string userId)
    {
        var notifications = await _unitOfWork.Notifications.GetAllAsync();
        return notifications.Count(n => n.UserId == userId && !n.IsRead && !n.IsDeleted && n.NotificationType != "ChatMessage");
    }

    public async Task MarkAsReadAsync(int notificationId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification != null)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.Now;
            _unitOfWork.Notifications.Update(notification);
            await _unitOfWork.CompleteAsync();
        }
    }

    public async Task MarkAllAsReadAsync(string userId)
    {
        var notifications = await _unitOfWork.Notifications.GetAllAsync();
        var unread = notifications.Where(n => n.UserId == userId && !n.IsRead && !n.IsDeleted);
        foreach (var n in unread)
        {
            n.IsRead = true;
            n.ReadAt = DateTime.Now;
            _unitOfWork.Notifications.Update(n);
        }
        await _unitOfWork.CompleteAsync();
    }

    public async Task MarkReferenceAsReadAsync(string referenceType, int referenceId)
    {
        var notifications = await _unitOfWork.Notifications.GetAllAsync();
        var targets = notifications.Where(n => n.ReferenceType == referenceType && n.ReferenceId == referenceId && !n.IsRead && !n.IsDeleted);
        foreach (var n in targets)
        {
            n.IsRead = true;
            n.ReadAt = DateTime.Now;
            _unitOfWork.Notifications.Update(n);
        }
        await _unitOfWork.CompleteAsync();
    }

    public async Task MarkChatNotificationsAsReadAsync(string userId, string senderId)
    {
        var notifications = await _unitOfWork.Notifications.GetAllAsync();
        var targets = notifications.Where(n => n.UserId == userId && n.NotificationType == "ChatMessage" && n.Data == senderId && !n.IsRead && !n.IsDeleted);
        foreach (var n in targets)
        {
            n.IsRead = true;
            n.ReadAt = DateTime.Now;
            _unitOfWork.Notifications.Update(n);
        }
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteNotificationAsync(int notificationId)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(notificationId);
        if (notification != null)
        {
            notification.IsDeleted = true;
            notification.DeletedAt = DateTime.Now;
            _unitOfWork.Notifications.Update(notification);
            await _unitOfWork.CompleteAsync();
        }
    }
}
