namespace SmartAIChatBot.Interfaces
{
    public interface IDocumentService
    {
        Task<bool> UploadDocumentAsync(IFormFile file, string category);
    }
}
