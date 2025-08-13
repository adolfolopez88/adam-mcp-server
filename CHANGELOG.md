# Changelog

Todos los cambios importantes del proyecto Adam MCP Server serán documentados en este archivo.

El formato está basado en [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
y este proyecto adhiere a [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Agregado
- Preparación para futuras características

## [1.0.0] - 2025-08-12

### Agregado
- 🚀 **Implementación inicial del servidor MCP Adam**
- 🌐 **API REST completa** con endpoints para procesamiento de URLs
- 🤖 **Integración con Claude AI** para análisis inteligente de contenido
- 🔍 **Sistema de web scraping robusto** con manejo de errores XPath mejorado
- 📖 **Documentación Swagger completa** con ejemplos curl integrados
- 🐳 **Containerización Docker** con mejores prácticas de seguridad
- ⚙️ **Docker Compose** para deployment simplificado
- 📋 **Protocolo MCP** implementación completa
- 🔧 **Configuración GitHub** completa con workflows CI/CD
- 📚 **Documentación comprensiva** con guías de uso y troubleshooting

### Características Principales

#### API Endpoints
- `POST /api/mcp/process` - Procesar URL con prompt personalizado
- `GET /api/mcp/health` - Health check del servicio  
- `GET /api/mcp/status` - Información detallada del servicio

#### Funcionalidades Técnicas
- **Web Scraping Inteligente**: Extracción de contenido con fallbacks múltiples
- **Manejo Robusto de Errores**: XPath expressions seguras y error recovery
- **Seguridad Docker**: Usuario no-root, permisos específicos
- **Documentación Interactiva**: Swagger UI con ejemplos prácticos
- **Monitoreo**: Health checks y logging estructurado

#### Archivos de Configuración
- `.gitignore` - Protección de secrets y archivos sensibles
- `.env.example` - Template de configuración
- `docker-compose.yml` - Orquestación de contenedores
- `Dockerfile` - Imagen multi-stage optimizada

#### Documentación
- `README.md` - Documentación principal del proyecto
- `README-DOCKER.md` - Guía específica de Docker
- `API-EXAMPLES.md` - Ejemplos avanzados de uso de API
- `TROUBLESHOOTING.md` - Guía de resolución de problemas
- `XPATH-FIX.md` - Documentación de corrección XPath
- `GITHUB-SETUP.md` - Guía de configuración de repositorio
- `CONTRIBUTING.md` - Guía para contribuidores

#### GitHub Integration
- **CI/CD Workflows**: Testing, building, security scanning, releases automáticas
- **Issue Templates**: Bug reports y feature requests estructurados
- **PR Template**: Checklist completo para code reviews
- **Security Scanning**: Trivy vulnerability scanner integrado

### Corregido
- 🔧 **Error XPath "Expression must evaluate to a node-set"**: Reemplazados wildcards problemáticos con selectores específicos
- 🐳 **Swagger accesibilidad**: Habilitado en todos los entornos, no solo Development
- ❤️ **Health check endpoint**: Corregido de `/health` a `/api/mcp/health`
- 🔒 **Permisos Docker**: Implementación de usuario no-root y permisos específicos

### Técnico
- **Framework**: .NET 9.0 con ASP.NET Core
- **Containerización**: Docker multi-stage build
- **Web Scraping**: HtmlAgilityPack con manejo de errores mejorado
- **AI Integration**: Claude API para procesamiento de contenido
- **Documentation**: Swagger/OpenAPI 3.0 con XML comments
- **Security**: Trivy scanning, secrets management
- **CI/CD**: GitHub Actions con testing automático

### Estructura del Proyecto
```
AdamMCPServer/
├── Controllers/MCPController.cs     # API REST endpoints
├── Models/MCPModels.cs             # Modelos de datos
├── Services/
│   ├── MCPServer.cs                # Servidor MCP principal
│   ├── WebScraperService.cs        # Web scraping robusto
│   └── ClaudeApiService.cs         # Integración Claude AI
├── Program.cs                      # Configuración aplicación
└── AdamMCPServer.csproj           # Proyecto .NET
```

### Dependencias Principales
- `Microsoft.AspNetCore.App` (9.0.x)
- `HtmlAgilityPack` (1.12.2) - Web scraping
- `Newtonsoft.Json` (13.0.3) - JSON processing
- `Swashbuckle.AspNetCore` (7.0.0) - Swagger documentation

---

## Notas de Versión

### v1.0.0 - Release Inicial
Esta es la primera versión estable de Adam MCP Server. Incluye todas las funcionalidades básicas para:

- ✅ Extracción inteligente de contenido web
- ✅ Análisis con Claude AI
- ✅ API REST documentada
- ✅ Deployment con Docker
- ✅ Monitoring y health checks
- ✅ Configuración GitHub completa

### Próximas Versiones
- 🔮 **v1.1.0**: Mejoras en performance y caching
- 🔮 **v1.2.0**: Soporte para múltiples modelos de AI
- 🔮 **v2.0.0**: Interfaz web para administración

---

### Links
- [1.0.0]: https://github.com/TU-USUARIO/adam-mcp-server/releases/tag/v1.0.0
- [Unreleased]: https://github.com/TU-USUARIO/adam-mcp-server/compare/v1.0.0...HEAD