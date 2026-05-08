using PharmacySystem.Application.DTOs;
using PharmacySystem.Domain.Entities;

namespace PharmacySystem.Application.Interfaces;

public interface IDrugService
{
    Task<IEnumerable<DrugDto>> GetAllDrugsAsync();
    Task<DrugDto?> GetDrugByIdAsync(int id);
    Task<IEnumerable<DrugDto>> SearchDrugsAsync(string query);
    Task<bool> AddToInventoryAsync(int pharmacyId, int drugId, int quantity, decimal price, DateTime expiry);
}

public interface ICompanyService
{
    Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync();
    Task<CompanyDto?> GetCompanyByIdAsync(int id);
    Task CreateCompanyAsync(CompanyDto dto);
    Task UpdateCompanyAsync(CompanyDto dto);
    Task DeleteCompanyAsync(int id);
    Task ToggleCompanyStatusAsync(int id, bool isActive);
}

public interface IPharmacyService
{
    Task<IEnumerable<PharmacyDto>> GetAllPharmaciesAsync();
    Task<PharmacyDto?> GetPharmacyByIdAsync(int id);
    Task CreatePharmacyAsync(PharmacyDto dto);
    Task UpdatePharmacyAsync(PharmacyDto dto);
    Task DeletePharmacyAsync(int id);
    Task TogglePharmacyStatusAsync(int id, bool isActive);
}

public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionPlanDto>> GetPlansAsync();
    Task<SubscriptionDto?> GetActiveSubscriptionAsync(int pharmacyId, bool isCompany);
    Task SubmitHostingRequestAsync(HostingRequestDto request);
    Task<IEnumerable<HostingRequestDto>> GetPendingRequestsAsync();
    Task<IEnumerable<HostingRequestDto>> GetRequestsByUserAsync(string userId);
    Task CancelRequestAsync(int requestId, string userId);
    Task ApproveRequestAsync(int requestId, string adminId, string managerUserId);
    Task RejectRequestAsync(int requestId, string ReasonAr, string adminId);
    Task MarkRequestAsReadAsync(int requestId);
    
    // Renewal Requests
    Task SubmitRenewalRequestAsync(int subscriptionId, int planId, string period, string userId);
    Task<IEnumerable<PharmacySystem.Domain.Entities.SubscriptionRenewalRequest>> GetPendingRenewalRequestsAsync();
    Task ApproveRenewalRequestAsync(int requestId, string adminId);
    Task RejectRenewalRequestAsync(int requestId, string ReasonAr, string adminId);
    Task MarkRenewalRequestAsReadAsync(int requestId);
    Task<IEnumerable<SubscriptionRenewalRequest>> GetRenewalRequestsByUserAsync(string userId);
}

public interface IChatService
{
    Task SendMessageAsync(ChatMessageDto message);
    Task<IEnumerable<ChatMessageDto>> GetChatHistoryAsync(string user1Id, string user2Id);
    Task<IEnumerable<ChatMessageDto>> GetUnreadMessagesAsync(string userId);
    Task MarkAsReadAsync(int messageId);
}

public interface INotificationService
{
    Task SendNotificationAsync(string userId, string title, string message, string? type = null, int? referenceId = null, string? referenceType = null, string? actionUrl = null, string? data = null);
    Task SendNotificationToAdminsAsync(string title, string message, string? type = null, int? referenceId = null, string? referenceType = null, string? actionUrl = null, string? data = null);
    Task<IEnumerable<PharmacySystem.Domain.Entities.Notification>> GetUserNotificationsAsync(string userId);
    Task<PharmacySystem.Domain.Entities.Notification?> GetNotificationByIdAsync(int id);
    Task<int> GetUnreadCountAsync(string userId);
    Task MarkAsReadAsync(int notificationId);
    Task MarkAllAsReadAsync(string userId);
    Task MarkReferenceAsReadAsync(string referenceType, int referenceId);
    Task MarkChatNotificationsAsReadAsync(string userId, string senderId);
    Task DeleteNotificationAsync(int notificationId);
}

public class ChatMessageDto
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public bool IsRead { get; set; }
}

public class SubscriptionPlanDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PlanNameAr { get; set; } = string.Empty;
    public decimal MonthlyPrice { get; set; }
    public decimal YearlyPrice { get; set; }
    public string CurrencyCode { get; set; } = "SAR";
    public string? DescriptionAr { get; set; }
}

