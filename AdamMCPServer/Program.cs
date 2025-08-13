using AdamMCPServer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Adam MCP Server API",
        Version = "v1",
        Description = @"API REST para el servidor MCP Adam que permite extraer contenido de sitios web y procesarlo con Claude AI.

## Ejemplos de uso con curl:

### Procesar URL con prompt:
```bash
curl -X POST ""http://localhost:8080/api/mcp/process"" \
  -H ""Content-Type: application/json"" \
  -d '{
    ""url"": ""https://example.com"",
    ""prompt"": ""Summarize the main points""
  }'
```

### Verificar estado de salud:
```bash
curl -X GET ""http://localhost:8080/api/mcp/health""
```

### Obtener información del servicio:
```bash
curl -X GET ""http://localhost:8080/api/mcp/status""
```",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Adam MCP Server",
            Url = new Uri("https://github.com/your-repo/adam-mcp-server")
        }
    });

    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddLogging(logBuilder =>
{
    logBuilder.AddConsole();
    logBuilder.SetMinimumLevel(LogLevel.Information);
});

builder.Services.AddHttpClient<IWebScraperService, WebScraperService>();
builder.Services.AddHttpClient<IClaudeApiService, ClaudeApiService>();
builder.Services.AddScoped<MCPServer>();

var app = builder.Build();

// Configure the HTTP request pipeline
// Enable Swagger in all environments for easier access
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Adam MCP Server API v1");
    c.RoutePrefix = "swagger";
});

app.UseRouting();
app.MapControllers();

var logger = app.Services.GetRequiredService<ILogger<Program>>();

try
{
    logger.LogInformation("Starting Adam MCP Server API...");
    
    // Start MCP Server in background
    var mcpServer = app.Services.GetRequiredService<MCPServer>();
    _ = Task.Run(async () =>
    {
        try
        {
            await mcpServer.RunAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in MCP Server background task");
        }
    });

    app.Run();
}
catch (Exception ex)
{
    logger.LogError(ex, "Fatal error in Adam MCP Server");
    Environment.Exit(1);
}
