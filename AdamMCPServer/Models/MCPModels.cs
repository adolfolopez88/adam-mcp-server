using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;

namespace AdamMCPServer.Models;

public class MCPMessage
{
    [JsonProperty("jsonrpc")]
    public string JsonRpc { get; set; } = "2.0";
    
    [JsonProperty("id")]
    public object? Id { get; set; }
    
    [JsonProperty("method")]
    public string? Method { get; set; }
    
    [JsonProperty("params")]
    public object? Params { get; set; }
    
    [JsonProperty("result")]
    public object? Result { get; set; }
    
    [JsonProperty("error")]
    public MCPError? Error { get; set; }
}

public class MCPError
{
    [JsonProperty("code")]
    public int Code { get; set; }
    
    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonProperty("data")]
    public object? Data { get; set; }
}

public class InitializeParams
{
    [JsonProperty("protocolVersion")]
    public string ProtocolVersion { get; set; } = "2024-11-05";
    
    [JsonProperty("capabilities")]
    public ClientCapabilities Capabilities { get; set; } = new();
    
    [JsonProperty("clientInfo")]
    public ClientInfo ClientInfo { get; set; } = new();
}

public class ClientCapabilities
{
    [JsonProperty("roots")]
    public RootsCapability? Roots { get; set; }
    
    [JsonProperty("sampling")]
    public object? Sampling { get; set; }
}

public class RootsCapability
{
    [JsonProperty("listChanged")]
    public bool? ListChanged { get; set; }
}

public class ClientInfo
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonProperty("version")]
    public string Version { get; set; } = string.Empty;
}

public class InitializeResult
{
    [JsonProperty("protocolVersion")]
    public string ProtocolVersion { get; set; } = "2024-11-05";
    
    [JsonProperty("capabilities")]
    public ServerCapabilities Capabilities { get; set; } = new();
    
    [JsonProperty("serverInfo")]
    public ServerInfo ServerInfo { get; set; } = new();
}

public class ServerCapabilities
{
    [JsonProperty("tools")]
    public object? Tools { get; set; }
    
    [JsonProperty("resources")]
    public object? Resources { get; set; }
    
    [JsonProperty("prompts")]
    public object? Prompts { get; set; }
    
    [JsonProperty("logging")]
    public object? Logging { get; set; }
}

public class ServerInfo
{
    [JsonProperty("name")]
    public string Name { get; set; } = "Adam MCP Server";
    
    [JsonProperty("version")]
    public string Version { get; set; } = "1.0.0";
}

public class Tool
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonProperty("inputSchema")]
    public ToolInputSchema InputSchema { get; set; } = new();
}

public class ToolInputSchema
{
    [JsonProperty("type")]
    public string Type { get; set; } = "object";
    
    [JsonProperty("properties")]
    public Dictionary<string, object> Properties { get; set; } = new();
    
    [JsonProperty("required")]
    public List<string> Required { get; set; } = new();
}

public class CallToolParams
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonProperty("arguments")]
    public Dictionary<string, object> Arguments { get; set; } = new();
}

public class CallToolResult
{
    [JsonProperty("content")]
    public List<ToolContent> Content { get; set; } = new();
    
    [JsonProperty("isError")]
    public bool? IsError { get; set; }
}

public class ToolContent
{
    [JsonProperty("type")]
    public string Type { get; set; } = "text";
    
    [JsonProperty("text")]
    public string Text { get; set; } = string.Empty;
}

/// <summary>
/// Solicitud para procesar una URL con un prompt específico
/// </summary>
public class ProcessRequest
{
    /// <summary>
    /// URL del sitio web a procesar (debe ser una URL válida y accesible)
    /// </summary>
    /// <example>https://example.com</example>
    [JsonProperty("url")]
    [Required(ErrorMessage = "URL es requerida")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Prompt o instrucciones para que Claude procese el contenido extraído
    /// </summary>
    /// <example>Summarize the main points of this article</example>
    [JsonProperty("prompt")]
    [Required(ErrorMessage = "Prompt es requerido")]
    public string Prompt { get; set; } = string.Empty;
}

/// <summary>
/// Respuesta del procesamiento de una URL con Claude AI
/// </summary>
public class ProcessResponse
{
    /// <summary>
    /// URL que fue procesada
    /// </summary>
    /// <example>https://example.com</example>
    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// Prompt utilizado para el procesamiento
    /// </summary>
    /// <example>Summarize the main points of this article</example>
    [JsonProperty("prompt")]
    public string Prompt { get; set; } = string.Empty;

    /// <summary>
    /// Cantidad de caracteres extraídos del sitio web
    /// </summary>
    /// <example>1250</example>
    [JsonProperty("scraped_content_length")]
    public int ScrapedContentLength { get; set; }

    /// <summary>
    /// Respuesta generada por Claude AI basada en el contenido y prompt
    /// </summary>
    /// <example>This article discusses the main benefits of cloud computing...</example>
    [JsonProperty("claude_response")]
    public string ClaudeResponse { get; set; } = string.Empty;

    /// <summary>
    /// Timestamp de cuando se completó el procesamiento
    /// </summary>
    /// <example>2025-08-12T10:30:00Z</example>
    [JsonProperty("processed_at")]
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}