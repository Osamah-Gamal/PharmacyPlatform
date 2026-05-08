using Microsoft.AspNetCore.SignalR;
using PharmacySystem.Application.Interfaces;

namespace PharmacySystem.Web.Hubs;

public class ChatHub : Hub
{
    private readonly IChatService _chatService;

    public ChatHub(IChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task SendMessage(string receiverId, string content)
    {
        var senderId = Context.UserIdentifier;
        if (string.IsNullOrEmpty(senderId)) return;

        var messageDto = new ChatMessageDto
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            Timestamp = DateTime.Now
        };

        // Persist to DB
        await _chatService.SendMessageAsync(messageDto);

        // Notify receiver and sender so the sender can update the UI immediately
        await Clients.Users(receiverId, senderId).SendAsync("ReceiveMessage", senderId, content, DateTime.Now.ToString("g"));
    }
}
