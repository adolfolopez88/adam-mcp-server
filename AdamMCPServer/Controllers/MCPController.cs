using Microsoft.AspNetCore.Mvc;
using AdamMCPServer.Services;
using AdamMCPServer.Models;
using System.ComponentModel.DataAnnotations;

namespace AdamMCPServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MCPController : ControllerBase
    {
        private readonly IWebScraperService _webScraperService;
        private readonly IClaudeApiService _claudeApiService;
        private readonly ILogger<MCPController> _logger;

        public MCPController(
            IWebScraperService webScraperService,
            IClaudeApiService claudeApiService,
            ILogger<MCPController> logger)
        {
            _webScraperService = webScraperService;
            _claudeApiService = claudeApiService;
            _logger = logger;
        }

        /// <summary>
        /// Procesa una URL con un prompt específico extrayendo contenido y analizándolo con Claude AI
        /// </summary>
        /// <param name="request">Objeto que contiene la URL y el prompt para procesar</param>
        /// <returns>Respuesta con el contenido procesado por Claude AI</returns>
        /// <response code="200">Procesamiento exitoso</response>
        /// <response code="400">Error en los parámetros de entrada</response>
        /// <response code="500">Error interno del servidor</response>
        /// <example>
        /// Ejemplo de uso con curl:
        /// 
        /// curl -X POST "http://localhost:8080/api/mcp/process" \
        ///   -H "Content-Type: application/json" \
        ///   -d '{
        ///     "url": "https://example.com",
        ///     "prompt": "Summarize the main points of this article"
        ///   }'
        /// </example>
        [HttpPost("process")]
        [ProducesResponseType(typeof(ProcessResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ProcessUrlWithPrompt([FromBody] ProcessRequest request)
        {
            try
            {
                _logger.LogInformation("Processing request for URL: {Url} with prompt: {Prompt}", 
                    request.Url, request.Prompt?.Substring(0, Math.Min(request.Prompt.Length, 50)) + "...");

                // Validate input
                if (string.IsNullOrEmpty(request.Url) || string.IsNullOrEmpty(request.Prompt))
                {
                    return BadRequest(new { error = "Both URL and prompt are required" });
                }

                if (!Uri.TryCreate(request.Url, UriKind.Absolute, out _))
                {
                    return BadRequest(new { error = "Invalid URL format" });
                }

                // Step 1: Scrape the website
                var scrapedContent = await _webScraperService.ExtractContentFromUrlAsync(request.Url);
                
                if (string.IsNullOrEmpty(scrapedContent))
                {
                    return BadRequest(new { error = "Failed to scrape content from the provided URL" });
                }

                _logger.LogInformation("Successfully scraped {ContentLength} characters from {Url}", 
                    scrapedContent.Length, request.Url);

                // Step 2: Send to Claude API with the prompt
                var claudeResponse = await _claudeApiService.ProcessWithClaudeAsync(scrapedContent, request.Prompt);

                if (string.IsNullOrEmpty(claudeResponse))
                {
                    return StatusCode(500, new { error = "Failed to process content with Claude API" });
                }

                _logger.LogInformation("Successfully processed content with Claude API");

                // Step 3: Return the response
                var response = new ProcessResponse
                {
                    Url = request.Url,
                    Prompt = request.Prompt,
                    ScrapedContentLength = scrapedContent.Length,
                    ClaudeResponse = claudeResponse,
                    ProcessedAt = DateTime.UtcNow
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing request for URL: {Url}", request.Url);
                return StatusCode(500, new { error = "Internal server error", details = ex.Message });
            }
        }

        /// <summary>
        /// Verifica el estado de salud del servidor MCP
        /// </summary>
        /// <returns>Estado de salud del servicio</returns>
        /// <response code="200">Servicio funcionando correctamente</response>
        /// <example>
        /// Ejemplo de uso con curl:
        /// 
        /// curl -X GET "http://localhost:8080/api/mcp/health"
        /// </example>
        [HttpGet("health")]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult Health()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Obtiene información detallada del estado del servidor y endpoints disponibles
        /// </summary>
        /// <returns>Información completa del servicio incluyendo versión y endpoints</returns>
        /// <response code="200">Información del servicio obtenida exitosamente</response>
        /// <example>
        /// Ejemplo de uso con curl:
        /// 
        /// curl -X GET "http://localhost:8080/api/mcp/status"
        /// </example>
        [HttpGet("status")]
        [ProducesResponseType(typeof(object), 200)]
        public IActionResult GetStatus()
        {
            return Ok(new 
            { 
                service = "Adam MCP Server",
                version = "1.0.0",
                status = "running",
                timestamp = DateTime.UtcNow,
                endpoints = new[]
                {
                    "POST /api/mcp/process - Process URL with prompt",
                    "GET /api/mcp/health - Health check",
                    "GET /api/mcp/status - Service status"
                }
            });
        }
    }
}