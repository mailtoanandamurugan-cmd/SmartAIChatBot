using Azure.AI.OpenAI;
using OpenAI.Chat;
using Microsoft.Extensions.Logging;
using System.Text;
using SmartAIChatBot.Interfaces;
using SmartAIChatBot.Models;

namespace SmartAIChatBot.Services
{
    public class ChatService : IChatService
    {
        private readonly AzureOpenAIClient _openAIClient;
        private readonly string _deployment;
        private readonly IStructuredKnowledgeRepository _structuredRepo;
        private readonly IUnstructuredKnowledgeRepository _unstructuredRepo;
        private readonly ICacheService _cache;
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            AzureOpenAIClient openAIClient,
            IConfiguration configuration,
            IStructuredKnowledgeRepository structuredRepo,
            IUnstructuredKnowledgeRepository unstructuredRepo,
            ICacheService cache,
            ILogger<ChatService> logger)
        {
            _openAIClient = openAIClient;
            _deployment = configuration["AzureOpenAI:DeploymentName"];
            _structuredRepo = structuredRepo;
            _unstructuredRepo = unstructuredRepo;
            _cache = cache;
            _logger = logger;
        }

        public async Task<string> GetChatResponseAsync(ChatQuery query, string userRole, string userId)
        {
            var key = $"Chat_{userRole}_{query.Question.ToLower().Trim()}";

            _logger.LogInformation("GetChatResponseAsync: Start processing question for userRole: {UserRole}, cache key: {CacheKey}", userRole, key);

            try
            {
                var cached = await _cache.GetAsync<string>(key);
                if (!string.IsNullOrEmpty(cached))
                {
                    _logger.LogInformation("GetChatResponseAsync: Cache hit for key {CacheKey}", key);
                    return cached;
                }
                _logger.LogInformation("GetChatResponseAsync: Cache miss for key {CacheKey}, querying knowledge sources", key);

                var contextBuilder = new StringBuilder();

                var structuredAnswer = await _structuredRepo.GetAnswerAsync(query.Question, userRole);
                if (!string.IsNullOrWhiteSpace(structuredAnswer))
                {
                    _logger.LogInformation("GetChatResponseAsync: Found structured knowledge for userRole {UserRole}", userRole);
                    contextBuilder.AppendLine("Structured Result:");
                    contextBuilder.AppendLine(structuredAnswer);
                }
                else
                {
                    var unstructuredContent = await _unstructuredRepo.GetRelevantContentAsync(query.Question, userRole);
                    if (!string.IsNullOrWhiteSpace(unstructuredContent))
                    {
                        _logger.LogInformation("GetChatResponseAsync: Found unstructured knowledge for userRole {UserRole}", userRole);
                        contextBuilder.AppendLine("Unstructured Result:");
                        contextBuilder.AppendLine(unstructuredContent);
                    }
                    else
                    {
                        _logger.LogWarning("GetChatResponseAsync: No relevant information found for userRole {UserRole}", userRole);
                        contextBuilder.AppendLine("No relevant information found in knowledge sources.");
                    }
                }

                var prompt = $"""
                    You are an intelligent enterprise assistant.
                    The user is from the '{userRole}' department.
                    Use the following knowledge to answer their question accurately:
                    {contextBuilder} Question: {query.Question}
                    """;

                _logger.LogInformation("GetChatResponseAsync: Calling Azure OpenAI for completion with deployment {Deployment}", _deployment);

                var messages = new List<ChatMessage>
                {
                    ChatMessage.CreateSystemMessage(prompt)
                };

                var chatClient = _openAIClient.GetChatClient(_deployment);
                var response = await chatClient.CompleteChatAsync(messages);

                var reply = response?.Value?.Content?.LastOrDefault()?.Text ?? "Sorry, I couldn't generate a response at this time.";

                await _cache.SetAsync(key, reply, TimeSpan.FromMinutes(10));
                _logger.LogInformation("GetChatResponseAsync: Cached response for key {CacheKey}", key);

                return reply;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetChatResponseAsync: Error while processing question for userRole {UserRole}", userRole);
                return "Sorry, an error occurred while processing your request.";
            }
        }
    }
}
