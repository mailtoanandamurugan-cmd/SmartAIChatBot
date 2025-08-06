using SmartAIChatBot.Models;

namespace SmartAIChatBot.Interfaces
{
    public interface IChatService
    {
        Task<string> GetChatResponseAsync(ChatQuery query, string userRole, string userId);
    }
}
