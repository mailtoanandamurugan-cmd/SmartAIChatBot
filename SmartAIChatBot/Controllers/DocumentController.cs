using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using SmartAIChatBot.Interfaces;

namespace SmartAIChatBot.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class DocumentController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly ILogger<DocumentController> _logger;

        public DocumentController(IDocumentService documentService, ILogger<DocumentController> logger)
        {
            _documentService = documentService;
            _logger = logger;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocument([FromForm] IFormFile file, string category)
        {
            if (file == null || file.Length == 0)
            {
                _logger.LogWarning("UploadDocument: No file uploaded.");
                return BadRequest(new { message = "No file uploaded." });
            }
            if (string.IsNullOrEmpty(category))
            {
                _logger.LogWarning("UploadDocument: File category not added.");
                return BadRequest(new { message = "File category not added." });
            }

            _logger.LogInformation("UploadDocument: Upload started for {FileName}, Size: {Size} bytes", file.FileName, file.Length);

            var stopwatch = Stopwatch.StartNew();

            try
            {
                var uploadResult = await _documentService.UploadDocumentAsync(file, category);

                stopwatch.Stop();

                if (!uploadResult)
                {
                    _logger.LogError("UploadDocument: Upload succeeded but indexer trigger failed for {FileName}.", file.FileName);
                    return StatusCode(StatusCodes.Status500InternalServerError, new
                    {
                        message = "Upload successful, but failed to trigger indexer."
                    });
                }

                _logger.LogInformation("UploadDocument: Upload and indexing completed successfully for {FileName}. Duration: {Elapsed}ms", file.FileName, stopwatch.ElapsedMilliseconds);

                return Ok(new { message = "File uploaded successfully and indexer triggered." });
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "UploadDocument: Exception during upload for {FileName}. Duration: {Elapsed}ms", file.FileName, stopwatch.ElapsedMilliseconds);

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred. Please contact support."
                });
            }
        }
    }
}
