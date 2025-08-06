using Azure.Storage.Blobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using SmartAIChatBot.Interfaces;
using Azure.Storage.Blobs.Models;

namespace SmartAIChatBot.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IConfiguration _config;
        private readonly ISearchIndexerService _indexerService;
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(
            IConfiguration config,
            ISearchIndexerService indexerService,
            ILogger<DocumentService> logger)
        {
            _config = config;
            _indexerService = indexerService;
            _logger = logger;
        }

        public async Task<bool> UploadDocumentAsync(IFormFile file, string category)
        {
            _logger.LogInformation("UploadDocumentAsync: Starting upload for {FileName} ({Size} bytes)", file.FileName, file.Length);

            try
            {
                await UploadToBlobAsync(file, category);

                _logger.LogInformation("UploadDocumentAsync: Upload successful for {FileName}. Triggering indexer.", file.FileName);

                var indexerResult = await TriggerIndexerAsync();

                if (!indexerResult)
                {
                    _logger.LogError("UploadDocumentAsync: Indexer trigger failed for {FileName}.", file.FileName);
                    return false;
                }

                _logger.LogInformation("UploadDocumentAsync: Indexer triggered successfully for {FileName}.", file.FileName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UploadDocumentAsync: Exception while uploading document {FileName}.", file.FileName);
                throw; 
            }
        }

        private async Task UploadToBlobAsync(IFormFile file, string category)
        {
            var connectionString = _config["AzureBlobStorage:ConnectionString"];
            var containerName = _config["AzureBlobStorage:ContainerName"];

            var blobServiceClient = new BlobServiceClient(connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            _logger.LogInformation("UploadToBlobAsync: Ensuring container '{Container}' exists.", containerName);
            await containerClient.CreateIfNotExistsAsync();

            var blobClient = containerClient.GetBlobClient(file.FileName);

            var blobHttpHeaders = new BlobHttpHeaders
            {
                ContentType = file.ContentType
            };

            var metadata = new Dictionary<string, string>
    {
        { "category", category.ToLowerInvariant() }
    };

            _logger.LogInformation("UploadToBlobAsync: Uploading file {FileName}.", file.FileName);
            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, new Azure.Storage.Blobs.Models.BlobUploadOptions
                {
                    HttpHeaders = blobHttpHeaders,
                    Metadata = metadata,
                    TransferOptions = new Azure.Storage.StorageTransferOptions
                    {
                        InitialTransferSize = 4 * 1024 * 1024,
                        MaximumTransferSize = 4 * 1024 * 1024
                    }
                });
            }
            _logger.LogInformation("UploadToBlobAsync: Upload completed for file {FileName}.", file.FileName);
        }

        private async Task<bool> TriggerIndexerAsync()
        {
            try
            {
                _logger.LogInformation("TriggerIndexerAsync: Calling indexer service.");
                var result = await _indexerService.RunIndexerAsync();
                _logger.LogInformation("TriggerIndexerAsync: Indexer service returned {Result}.", result);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "TriggerIndexerAsync: Exception while triggering indexer.");
                throw;
            }
        }
    }
}
