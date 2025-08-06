namespace SmartAIChatBot.Interfaces
{
    public interface ISearchIndexerService
    {
        Task<bool> RunIndexerAsync();
    }
}
