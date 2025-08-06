namespace SmartAIChatBot.Interfaces
{
    public interface IUnstructuredKnowledgeRepository
    {
        Task<string> GetRelevantContentAsync(string question, string userRole);
    }
}