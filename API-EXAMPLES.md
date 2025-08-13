# Ejemplos de Uso de la API - Adam MCP Server

## Acceso a la Documentación

- **Swagger UI**: http://localhost:8080/swagger
- **API JSON**: http://localhost:8080/swagger/v1/swagger.json

## Endpoints Disponibles con Ejemplos curl

### 1. POST /api/mcp/process - Procesar URL con Prompt

**Descripción**: Extrae contenido de una URL y lo procesa con Claude AI usando un prompt específico.

**Ejemplo curl básico**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://example.com",
    "prompt": "Summarize the main points of this article"
  }'
```

**Ejemplo curl con URL de noticia real**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://www.bbc.com/news",
    "prompt": "Extract the top 3 news headlines and provide a brief summary of each"
  }'
```

**Ejemplo curl con análisis técnico**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://docs.microsoft.com/en-us/dotnet/",
    "prompt": "List the main .NET framework features mentioned on this page"
  }'
```

**Respuesta esperada**:
```json
{
  "url": "https://example.com",
  "prompt": "Summarize the main points of this article",
  "scraped_content_length": 1250,
  "claude_response": "This article discusses the main benefits of cloud computing including scalability, cost-effectiveness, and improved accessibility...",
  "processed_at": "2025-08-12T22:15:30Z"
}
```

**Códigos de respuesta**:
- `200`: Procesamiento exitoso
- `400`: Error en parámetros (URL inválida, campos faltantes)
- `500`: Error interno del servidor

---

### 2. GET /api/mcp/health - Verificar Estado de Salud

**Descripción**: Verifica que el servidor esté funcionando correctamente.

**Ejemplo curl**:
```bash
curl -X GET "http://localhost:8080/api/mcp/health"
```

**Ejemplo curl con formato de salida**:
```bash
curl -X GET "http://localhost:8080/api/mcp/health" | jq '.'
```

**Respuesta esperada**:
```json
{
  "status": "healthy",
  "timestamp": "2025-08-12T22:15:30Z"
}
```

**Códigos de respuesta**:
- `200`: Servicio funcionando correctamente

---

### 3. GET /api/mcp/status - Información del Servicio

**Descripción**: Obtiene información detallada del servidor incluyendo versión y endpoints disponibles.

**Ejemplo curl**:
```bash
curl -X GET "http://localhost:8080/api/mcp/status"
```

**Ejemplo curl con headers de salida**:
```bash
curl -X GET "http://localhost:8080/api/mcp/status" \
  -H "Accept: application/json" \
  -v
```

**Respuesta esperada**:
```json
{
  "service": "Adam MCP Server",
  "version": "1.0.0",
  "status": "running",
  "timestamp": "2025-08-12T22:15:30Z",
  "endpoints": [
    "POST /api/mcp/process - Process URL with prompt",
    "GET /api/mcp/health - Health check",
    "GET /api/mcp/status - Service status"
  ]
}
```

**Códigos de respuesta**:
- `200`: Información obtenida exitosamente

---

## Ejemplos de Uso Avanzados

### Procesamiento con diferentes tipos de contenido

**Análisis de documentación técnica**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://developer.mozilla.org/en-US/docs/Web/JavaScript",
    "prompt": "Create a beginner-friendly summary of JavaScript features"
  }'
```

**Extracción de datos de productos**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://www.amazon.com/dp/PRODUCT_ID",
    "prompt": "Extract product name, price, and key features"
  }'
```

**Análisis de artículos científicos**:
```bash
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://arxiv.org/abs/paper-id",
    "prompt": "Summarize the research methodology and key findings"
  }'
```

### Monitoreo y debugging

**Verificar conectividad**:
```bash
# Ping rápido al health endpoint
curl -f http://localhost:8080/api/mcp/health && echo "✅ Server is healthy" || echo "❌ Server is down"
```

**Obtener métricas del servicio**:
```bash
# Obtener información completa del estado
curl -s http://localhost:8080/api/mcp/status | jq '.timestamp, .version, .status'
```

**Test de carga básico**:
```bash
# Ejecutar múltiples requests simultáneas
for i in {1..5}; do
  curl -X GET "http://localhost:8080/api/mcp/health" &
done
wait
```

---

## Manejo de Errores

### Error 400 - Bad Request

```bash
# Request sin URL
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "prompt": "Summarize this"
  }'
```

**Respuesta**:
```json
{
  "error": "Both URL and prompt are required"
}
```

### Error 400 - URL Inválida

```bash
# URL malformada
curl -X POST "http://localhost:8080/api/mcp/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "not-a-valid-url",
    "prompt": "Summarize this"
  }'
```

**Respuesta**:
```json
{
  "error": "Invalid URL format"
}
```

---

## Scripts de Automatización

### Script bash para testing

```bash
#!/bin/bash
# test-api.sh

BASE_URL="http://localhost:8080/api/mcp"

echo "🔍 Testing Adam MCP Server API..."

# Test health endpoint
echo "1. Health check..."
curl -s "$BASE_URL/health" | jq '.status'

# Test status endpoint  
echo "2. Status check..."
curl -s "$BASE_URL/status" | jq '.service, .version'

# Test process endpoint
echo "3. Process test..."
curl -X POST "$BASE_URL/process" \
  -H "Content-Type: application/json" \
  -d '{
    "url": "https://httpbin.org/html",
    "prompt": "What is this page about?"
  }' | jq '.claude_response'

echo "✅ API testing completed!"
```

### Script PowerShell para Windows

```powershell
# test-api.ps1

$BaseUrl = "http://localhost:8080/api/mcp"

Write-Host "🔍 Testing Adam MCP Server API..." -ForegroundColor Green

# Test health endpoint
Write-Host "1. Health check..."
$health = Invoke-RestMethod -Uri "$BaseUrl/health" -Method Get
Write-Host "Status: $($health.status)" -ForegroundColor Yellow

# Test status endpoint
Write-Host "2. Status check..."
$status = Invoke-RestMethod -Uri "$BaseUrl/status" -Method Get
Write-Host "Service: $($status.service) v$($status.version)" -ForegroundColor Yellow

# Test process endpoint
Write-Host "3. Process test..."
$body = @{
    url = "https://httpbin.org/html"
    prompt = "What is this page about?"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "$BaseUrl/process" -Method Post -Body $body -ContentType "application/json"
Write-Host "Response length: $($response.claude_response.Length) chars" -ForegroundColor Yellow

Write-Host "✅ API testing completed!" -ForegroundColor Green
```

---

## Tips y Mejores Prácticas

1. **Siempre incluir Content-Type**: Use `-H "Content-Type: application/json"` para requests POST
2. **Validar URLs**: Asegúrese de que las URLs sean accesibles públicamente
3. **Prompts específicos**: Use prompts claros y específicos para mejores resultados
4. **Timeout**: Para URLs lentas, considere aumentar el timeout de curl con `--max-time 60`
5. **Formato de salida**: Use `| jq '.'` para formatear JSON de manera legible
6. **Monitoreo**: Use el endpoint `/health` para monitoreo automatizado