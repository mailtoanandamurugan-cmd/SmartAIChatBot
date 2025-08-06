namespace SmartAIChatBot.Interfaces
{
    public interface IStructuredKnowledgeRepository
    {
        Task<string?> GetAnswerAsync(string question, string role);
    }
}
