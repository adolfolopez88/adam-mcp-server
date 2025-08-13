# Guía de Resolución de Problemas - Adam MCP Server

## Problema: No se puede acceder a Swagger UI desde el contenedor

### Síntomas
- Contenedor ejecutándose correctamente
- Puerto 8080 expuesto
- No se puede acceder a `http://localhost:8080/swagger`

### Problemas Identificados y Soluciones

#### 1. **Swagger solo habilitado en Development Mode**
**Problema:** Por defecto, Swagger solo se habilitaba cuando `app.Environment.IsDevelopment()` era true.

**Solución Aplicada:**
```csharp
// ANTES (Program.cs)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// DESPUÉS (Program.cs)
// Enable Swagger in all environments for easier access
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Adam MCP Server API v1");
    c.RoutePrefix = "swagger";
});
```

#### 2. **Health Check Endpoint Incorrecto**
**Problema:** El health check en docker-compose.yml apuntaba a `/health` en lugar de `/api/mcp/health`.

**Solución Aplicada:**
```yaml
# ANTES (docker-compose.yml)
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:8080/health"]

# DESPUÉS (docker-compose.yml)
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:8080/api/mcp/health"]
```

#### 3. **Múltiples Contenedores Ejecutándose**
**Problema:** Había múltiples instancias del contenedor ejecutándose, causando conflictos de puertos.

**Solución:**
```bash
# Detener todos los contenedores
docker-compose down
docker stop <container_id>
docker rm <container_id>

# Reconstruir y reiniciar
docker-compose up -d --build
```

### Verificación de la Solución

Una vez aplicadas las correcciones, verifica que todo funciona:

```bash
# 1. Verificar contenedor ejecutándose
docker ps

# 2. Verificar logs del contenedor
docker logs adam-server

# 3. Probar endpoints directamente
curl http://localhost:8080/api/mcp/health
curl http://localhost:8080/api/mcp/status

# 4. Verificar Swagger UI
curl -s http://localhost:8080/swagger/index.html | head -5
```

### URLs de Verificación

- **Swagger UI**: http://localhost:8080/swagger
- **API Health**: http://localhost:8080/api/mcp/health
- **API Status**: http://localhost:8080/api/mcp/status
- **Swagger JSON**: http://localhost:8080/swagger/v1/swagger.json

### Comandos de Diagnóstico

```bash
# Ver contenedores ejecutándose
docker ps

# Ver logs en tiempo real
docker logs -f adam-server

# Inspeccionar configuración del contenedor
docker inspect adam-server

# Verificar puertos expuestos
docker port adam-server

# Ejecutar comando dentro del contenedor
docker exec -it adam-server /bin/bash

# Probar conectividad desde dentro del contenedor
docker exec adam-server curl http://localhost:8080/api/mcp/health
```

### Problemas Adicionales Posibles

#### Firewall/Antivirus
- Verificar que el puerto 8080 no esté bloqueado
- Deshabilitar temporalmente el firewall para probar

#### Docker Desktop
- Verificar que Docker Desktop esté ejecutándose
- Reiniciar Docker Desktop si es necesario

#### Conflictos de Puerto
```bash
# Verificar qué está usando el puerto 8080
netstat -an | findstr :8080

# Usar un puerto diferente si es necesario
docker run -p 8081:8080 adam-mcp-server
```

#### Configuración de Red
```bash
# Verificar redes de Docker
docker network ls

# Inspeccionar la red del contenedor
docker network inspect adam_default
```

### Estado Final
✅ Swagger UI accesible en http://localhost:8080/swagger
✅ Health check funcionando correctamente
✅ Todos los endpoints API disponibles
✅ Contenedor ejecutándose de forma estable