# Adam MCP Server

Servidor MCP (.NET) que proporciona capacidades de extracción de contenido web integrado con la API de Claude, con API REST para interacción externa.

## Características

- **Protocolo MCP**: Implementación completa del Model Context Protocol
- **API REST**: Endpoints HTTP para interacción externa con Swagger UI
- **Web Scraping**: Extracción inteligente de contenido desde URLs
- **Integración Claude**: Análisis de contenido usando la API de Claude
- **Dockerizado**: Contenedor Docker listo para producción
- **Arquitectura Modular**: Servicios separados para cada funcionalidad

## Configuración

### Prerrequisitos

- .NET 9.0 o superior
- Clave API de Claude (opcional, pero recomendada)

### Variables de Entorno

```bash
# Opcional: Para usar la integración con Claude
export CLAUDE_API_KEY=your_claude_api_key_here
```

### Instalación

```bash
# Clonar y construir el proyecto
dotnet restore
dotnet build
```

## Uso

### Ejecutar el Servidor

#### Modo Desarrollo
```bash
dotnet run
```

#### Con Docker
```bash
# Usando Docker Compose (recomendado)
docker-compose up -d

# O manualmente
docker run -d --name adam-server -p 8080:8080 -e CLAUDE_API_KEY=tu_api_key adam-mcp-server
```

El servidor expone una API REST en el puerto 8080 y también ejecuta el protocolo MCP en segundo plano.

### API REST Endpoints

#### POST /api/mcp/process

Procesa una URL con un prompt específico.

**Request Body:**
```json
{
  "url": "https://example.com",
  "prompt": "Summarize the main points of this article"
}
```

**Response:**
```json
{
  "url": "https://example.com",
  "prompt": "Summarize the main points of this article",
  "scraped_content_length": 1250,
  "claude_response": "Summary of the article...",
  "processed_at": "2025-08-12T10:30:00Z"
}
```

#### GET /api/mcp/health

Health check endpoint que retorna el estado del servicio.

#### GET /api/mcp/status

Información detallada del estado del servicio y endpoints disponibles.

### Swagger UI

Cuando el servidor está ejecutándose en modo desarrollo, puedes acceder a la documentación interactiva de Swagger en:

```
http://localhost:8080/swagger
```

### Herramientas MCP Disponibles

#### scrape_website

Extrae y analiza contenido de una página web via protocolo MCP.

**Parámetros:**
- `url` (requerido): URL del sitio web a analizar
- `prompt` (opcional): Instrucciones específicas para el análisis con Claude

**Ejemplo de uso MCP:**
```json
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "tools/call",
  "params": {
    "name": "scrape_website",
    "arguments": {
      "url": "https://example.com",
      "prompt": "Extrae los puntos clave y resúmelos en español"
    }
  }
}
```

## Arquitectura

### Componentes Principales

1. **Program.cs**: Configuración de la aplicación web ASP.NET Core con Swagger
2. **MCPController**: Controlador REST API que expone endpoints HTTP
3. **MCPServer**: Maneja el protocolo MCP y ruteo de mensajes (ejecuta en background)
4. **WebScraperService**: Extrae contenido de páginas web usando HtmlAgilityPack
5. **ClaudeApiService**: Integra con la API de Claude para análisis de contenido
6. **MCPModels**: Modelos de datos para el protocolo MCP y API REST

### Flujo de Procesamiento

#### Via API REST
1. Cliente HTTP envía POST request a `/api/mcp/process`
2. MCPController valida parámetros (URL y prompt)
3. WebScraperService extrae contenido de la URL
4. ClaudeApiService procesa el contenido con el prompt
5. Respuesta estructurada retornada como JSON

#### Via Protocolo MCP
1. Cliente MCP envía solicitud JSON-RPC
2. MCPServer procesa el mensaje según el protocolo
3. Para `scrape_website`:
   - Extrae contenido de la URL especificada
   - Envía contenido a Claude para análisis (si está configurado)
   - Retorna resultado procesado al cliente

## Desarrollo

### Comandos Útiles

```bash
# Compilar
dotnet build

# Ejecutar
dotnet run

# Ejecutar con logging detallado
dotnet run --verbosity detailed

# Compilar para producción
dotnet build --configuration Release
```

### Estructura de Archivos

```
AdamMCPServer/
├── Controllers/
│   └── MCPController.cs      # Controlador API REST
├── Models/
│   └── MCPModels.cs          # Modelos del protocolo MCP y API
├── Services/
│   ├── MCPServer.cs          # Servidor principal MCP
│   ├── WebScraperService.cs  # Servicio de web scraping
│   └── ClaudeApiService.cs   # Integración con Claude API
├── Program.cs                # Configuración aplicación web
├── AdamMCPServer.csproj      # Archivo de proyecto .NET
└── README.md                 # Este archivo
```

## Docker

El proyecto incluye soporte completo para Docker:

- **Dockerfile**: Imagen multi-stage con seguridad mejorada
- **docker-compose.yml**: Configuración para desarrollo y producción
- **README-DOCKER.md**: Instrucciones detalladas de ejecución

### Ejecución Rápida con Docker

```bash
# Construir y ejecutar
docker-compose up -d

# Ver logs
docker-compose logs -f

# Acceder a Swagger UI
# http://localhost:8080/swagger
```

## URLs Importantes

- **API Base**: `http://localhost:8080/api/mcp/`
- **Swagger UI**: `http://localhost:8080/swagger`
- **Health Check**: `http://localhost:8080/api/mcp/health`
- **Status**: `http://localhost:8080/api/mcp/status`