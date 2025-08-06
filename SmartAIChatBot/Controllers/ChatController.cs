using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SmartAIChatBot.Interfaces;
using SmartAIChatBot.Models;
using Microsoft.Extensions.Logging;

namespace SmartAIChatBot.Controllers
{
    [Authorize(Roles = "HR,IT,Finance,Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;
        private readonly ILogger<ChatController> _logger;

        public ChatController(IChatService chatService, ILogger<ChatController> logger)
        {
            _chatService = chatService;
            _logger = logger;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] ChatQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.Question))
            {
                _logger.LogWarning("Chat ask failed: Question was empty or null.");
                return BadRequest("Question is required.");
            }

            try
            {
                var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrWhiteSpace(userRole))
                {
                    _logger.LogWarning("Chat ask failed: User role not found in JWT token.");
                    return Forbid("User role not found in token.");
                }

                _logger.LogInformation("Chat ask received from UserId: {UserId}, Role: {UserRole}, Question: {Question}",
                    userId ?? "Unknown", userRole, query.Question);

                var response = await _chatService.GetChatResponseAsync(query, userRole, userId);

                _logger.LogInformation("Chat response generated successfully for UserId: {UserId}", userId ?? "Unknown");

                return Ok(new { response });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat request for Question: {Question}", query.Question);
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
