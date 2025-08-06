using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using SmartAIChatBot.Interfaces;

namespace SmartAIChatBot.Services
{
    public class SearchIndexerService : ISearchIndexerService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<SearchIndexerService> _logger;

        public SearchIndexerService(HttpClient httpClient, IConfiguration configuration, ILogger<SearchIndexerService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> RunIndexerAsync()
        {
            string serviceName = _configuration["AzureIndexer:ServiceName"];
            string apiKey = _configuration["AzureOpenAI:ApiKey"];
            string indexerName = _configuration["AzureIndexer:IndexerName"];

            var requestUri = $"https://{serviceName}.search.windows.net/indexers/{indexerName}/run?api-version=2024-07-01";

            _logger.LogInformation("Triggering Azure Search indexer '{IndexerName}' on service '{ServiceName}'", indexerName, serviceName);

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                request.Headers.Add("api-key", apiKey);
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var response = await _httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Indexer '{IndexerName}' triggered successfully.", indexerName);
                    return true;
                }
                else
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to trigger indexer '{IndexerName}'. StatusCode: {StatusCode}, Response: {ResponseContent}",
                        indexerName, response.StatusCode, responseContent);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred while triggering indexer '{IndexerName}'", indexerName);
                return false;
            }
        }
    }
}
