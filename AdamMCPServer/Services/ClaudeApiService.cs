using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;

namespace AdamMCPServer.Services;

public interface IClaudeApiService
{
    Task<string> ProcessWithClaudeAsync(string content, string prompt);
}

public class ClaudeApiService : IClaudeApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ClaudeApiService> _logger;
    private readonly string? _apiKey;

    public ClaudeApiService(HttpClient httpClient, ILogger<ClaudeApiService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = Environment.GetEnvironmentVariable("CLAUDE_API_KEY");
        
        if (string.IsNullOrEmpty(_apiKey))
        {
            _logger.LogWarning("Claude API key not found in environment variables. Set CLAUDE_API_KEY to use Claude integration.");
        }
    }

    public async Task<string> ProcessWithClaudeAsync(string content, string prompt)
    {
        try
        {
            if (string.IsNullOrEmpty(_apiKey))
            {
                _logger.LogWarning("Claude API key not configured. Returning raw content.");
                return $"Claude API not configured. Raw content:\n\n{content}";
            }

            _logger.LogInformation("Processing content with Claude API");

            var requestBody = new
            {
                model = "claude-3-haiku-20240307",
                max_tokens = 4000,
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = $"{prompt}\n\nContent to analyze:\n{content}"
                    }
                }
            };

            var json = JsonConvert.SerializeObject(requestBody);
            var requestContent = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
            _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");

            var response = await _httpClient.PostAsync("https://api.anthropic.com/v1/messages", requestContent);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Claude API error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                throw new HttpRequestException($"Claude API error: {response.StatusCode}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var claudeResponse = JsonConvert.DeserializeObject<ClaudeApiResponse>(responseJson);

            var result = claudeResponse?.Content?.FirstOrDefault()?.Text ?? "No response from Claude";
            
            _logger.LogInformation("Successfully processed content with Claude API");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing content with Claude API");
            return $"Error processing with Claude: {ex.Message}\n\nOriginal content:\n{content}";
        }
    }
}

public class ClaudeApiResponse
{
    [JsonProperty("content")]
    public List<ClaudeContent>? Content { get; set; }
}

public class ClaudeContent
{
    [JsonProperty("text")]
    public string? Text { get; set; }
    
    [JsonProperty("type")]
    public string? Type { get; set; }
}