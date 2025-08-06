using SmartAIChatBot.Models;

namespace SmartAIChatBot.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(Users user);
    }
}
