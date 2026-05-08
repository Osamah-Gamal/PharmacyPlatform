using PharmacySystem.Application.DTOs;
using PharmacySystem.Application.Interfaces;
using PharmacySystem.Domain.Entities;
using PharmacySystem.Domain.Interfaces;

namespace PharmacySystem.Application.Services;

public class ChatService : IChatService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;

    public ChatService(IUnitOfWork unitOfWork, INotificationService notificationService)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
    }

    public async Task SendMessageAsync(ChatMessageDto dto)
    {
        var message = new ChatMessage
        {
            SenderId = dto.SenderId,
            ReceiverId = dto.ReceiverId,
            Content = dto.Content,
            Timestamp = DateTime.Now,
            IsRead = false
        };

        await _unitOfWork.ChatMessages.AddAsync(message);
        await _unitOfWork.CompleteAsync();

        // Notify Receiver
        await _notificationService.SendNotificationAsync(
            dto.ReceiverId,
            "New Message",
            $"You received a new message from {dto.SenderName ?? "a user"}",
            "ChatMessage",
            message.Id,
            "ChatMessage",
            $"/Chat?receiverId={dto.SenderId}",
            dto.SenderId
        );
    }

    public async Task<IEnumerable<ChatMessageDto>> GetChatHistoryAsync(string user1Id, string user2Id)
    {
        var messages = await _unitOfWork.ChatMessages.GetAllAsync();
        
        return messages
            .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) || 
                        (m.SenderId == user2Id && m.ReceiverId == user1Id))
            .OrderBy(m => m.Timestamp)
            .Select(m => new ChatMessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                Timestamp = m.Timestamp,
                IsRead = m.IsRead
            });
    }

    public async Task<IEnumerable<ChatMessageDto>> GetUnreadMessagesAsync(string userId)
    {
        var messages = await _unitOfWork.ChatMessages.GetAllAsync();
        
        return messages
            .Where(m => m.ReceiverId == userId && !m.IsRead)
            .OrderByDescending(m => m.Timestamp)
            .Select(m => new ChatMessageDto
            {
                Id = m.Id,
                SenderId = m.SenderId,
                ReceiverId = m.ReceiverId,
                Content = m.Content,
                Timestamp = m.Timestamp,
                IsRead = m.IsRead
            });
    }

    public async Task MarkAsReadAsync(int messageId)
    {
        var message = await _unitOfWork.ChatMessages.GetByIdAsync(messageId);
        if (message != null)
        {
            message.IsRead = true;
            _unitOfWork.ChatMessages.Update(message);
            await _unitOfWork.CompleteAsync();
        }
    }
}
