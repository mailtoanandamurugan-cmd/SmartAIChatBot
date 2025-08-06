using Azure.Search.Documents;
using Azure.Search.Documents.Models;
using System.Text;
using SmartAIChatBot.Interfaces;

namespace SmartAIChatBot.Repositories
{
    public class UnstructuredKnowledgeRepository : IUnstructuredKnowledgeRepository
    {
        private readonly SearchClient _searchClient;

        public UnstructuredKnowledgeRepository(SearchClient searchClient)
        {
            _searchClient = searchClient;
        }

        public async Task<string> GetRelevantContentAsync(string question, string userRole)
        {
            var retrievedContent = new StringBuilder();

            var options = new SearchOptions
            {
                Size = 3, 
                Filter = $"category eq '{userRole}'",
                QueryType = SearchQueryType.Simple
            };

            var searchResults = await _searchClient.SearchAsync<SearchDocument>(question, options);

            await foreach (var result in searchResults.Value.GetResultsAsync())
            {
                if (result.Document.TryGetValue("content", out var content) && content is string text)
                    retrievedContent.AppendLine(text);
            }

            return retrievedContent.ToString();
        }
    }
}
