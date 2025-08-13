using AdamMCPServer.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;

namespace AdamMCPServer.Services;

public class MCPServer
{
    private readonly IWebScraperService _webScraperService;
    private readonly IClaudeApiService _claudeApiService;
    private readonly ILogger<MCPServer> _logger;
    private bool _initialized = false;

    public MCPServer(
        IWebScraperService webScraperService,
        IClaudeApiService claudeApiService,
        ILogger<MCPServer> logger)
    {
        _webScraperService = webScraperService;
        _claudeApiService = claudeApiService;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("Starting Adam MCP Server...");
        
        try
        {
            while (true)
            {
                var input = await Console.In.ReadLineAsync();
                if (string.IsNullOrEmpty(input))
                    continue;

                var response = await ProcessMessageAsync(input);
                Console.WriteLine(response);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in MCP server main loop");
        }
    }

    public async Task<string> ProcessMessageAsync(string messageJson)
    {
        try
        {
            var message = JsonConvert.DeserializeObject<MCPMessage>(messageJson);
            if (message == null)
            {
                return CreateErrorResponse(null, -32700, "Parse error");
            }

            return message.Method switch
            {
                "initialize" => await HandleInitializeAsync(message),
                "initialized" => HandleInitialized(message),
                "tools/list" => HandleToolsList(message),
                "tools/call" => await HandleToolCallAsync(message),
                "ping" => HandlePing(message),
                _ => CreateErrorResponse(message.Id, -32601, $"Method not found: {message.Method}")
            };
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error");
            return CreateErrorResponse(null, -32700, "Parse error");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message");
            return CreateErrorResponse(null, -32603, "Internal error");
        }
    }

    private Task<string> HandleInitializeAsync(MCPMessage message)
    {
        _logger.LogInformation("Handling initialize request");

        var result = new InitializeResult
        {
            Capabilities = new ServerCapabilities
            {
                Tools = new { },
                Resources = new { },
                Prompts = new { }
            },
            ServerInfo = new ServerInfo
            {
                Name = "Adam MCP Server",
                Version = "1.0.0"
            }
        };

        _initialized = true;

        var response = JsonConvert.SerializeObject(new MCPMessage
        {
            Id = message.Id,
            Result = result
        });

        return Task.FromResult(response);
    }

    private string HandleInitialized(MCPMessage message)
    {
        _logger.LogInformation("Client initialization completed");
        return string.Empty;
    }

    private string HandleToolsList(MCPMessage message)
    {
        var tools = new[]
        {
            new Tool
            {
                Name = "scrape_website",
                Description = "Extract and analyze content from a website URL using Claude AI",
                InputSchema = new ToolInputSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, object>
                    {
                        ["url"] = new
                        {
                            type = "string",
                            description = "The URL of the website to scrape and analyze"
                        },
                        ["prompt"] = new
                        {
                            type = "string", 
                            description = "Optional prompt for Claude to analyze the content (default: summarize the content)",
                            @default = "Summarize the main content and key points from this webpage"
                        }
                    },
                    Required = new List<string> { "url" }
                }
            }
        };

        return JsonConvert.SerializeObject(new MCPMessage
        {
            Id = message.Id,
            Result = new { tools }
        });
    }

    private async Task<string> HandleToolCallAsync(MCPMessage message)
    {
        try
        {
            var paramsJson = JsonConvert.SerializeObject(message.Params);
            var toolCall = JsonConvert.DeserializeObject<CallToolParams>(paramsJson);

            if (toolCall == null)
            {
                return CreateErrorResponse(message.Id, -32602, "Invalid tool call parameters");
            }

            switch (toolCall.Name)
            {
                case "scrape_website":
                    return await HandleScrapeWebsiteAsync(message.Id, toolCall.Arguments);
                default:
                    return CreateErrorResponse(message.Id, -32601, $"Unknown tool: {toolCall.Name}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling tool call");
            return CreateErrorResponse(message.Id, -32603, $"Tool execution error: {ex.Message}");
        }
    }

    private async Task<string> HandleScrapeWebsiteAsync(object? messageId, Dictionary<string, object> arguments)
    {
        try
        {
            if (!arguments.TryGetValue("url", out var urlObj) || urlObj?.ToString() is not string url)
            {
                return CreateErrorResponse(messageId, -32602, "Missing or invalid 'url' parameter");
            }

            var prompt = "Summarize the main content and key points from this webpage";
            if (arguments.TryGetValue("prompt", out var promptObj) && promptObj?.ToString() is string customPrompt)
            {
                prompt = customPrompt;
            }

            _logger.LogInformation("Scraping website: {Url}", url);

            var scrapedContent = await _webScraperService.ExtractContentFromUrlAsync(url);
            
            var analyzedContent = await _claudeApiService.ProcessWithClaudeAsync(scrapedContent, prompt);

            var result = new CallToolResult
            {
                Content = new List<ToolContent>
                {
                    new()
                    {
                        Type = "text",
                        Text = analyzedContent
                    }
                }
            };

            return JsonConvert.SerializeObject(new MCPMessage
            {
                Id = messageId,
                Result = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error scraping website");
            return CreateErrorResponse(messageId, -32603, $"Website scraping error: {ex.Message}");
        }
    }

    private string HandlePing(MCPMessage message)
    {
        return JsonConvert.SerializeObject(new MCPMessage
        {
            Id = message.Id,
            Result = new { }
        });
    }

    private string CreateErrorResponse(object? id, int code, string message)
    {
        return JsonConvert.SerializeObject(new MCPMessage
        {
            Id = id,
            Error = new MCPError
            {
                Code = code,
                Message = message
            }
        });
    }
}