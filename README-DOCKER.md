# Instrucciones de Ejecución del Contenedor Docker

## Requisitos Previos
- Docker Desktop instalado y ejecutándose
- Git (para clonar el repositorio)

## Construcción del Contenedor

1. **Clonar el repositorio** (si no lo has hecho):
```bash
git clone <repository-url>
cd Adam
```

2. **Construir la imagen Docker**:
```bash
docker build -t adam-mcp-server .
```

## Ejecución del Contenedor

### Ejecución Básica
```bash
docker run -d --name adam-server adam-mcp-server
```

### Ejecución con Variables de Entorno
```bash
docker run -d --name adam-server \
  -e CLAUDE_API_KEY=tu_api_key_aqui \
  -e MCP_PORT=8080 \
  adam-mcp-server
```

### Ejecución con Puerto Expuesto
```bash
docker run -d --name adam-server \
  -p 8080:8080 \
  -e CLAUDE_API_KEY=tu_api_key_aqui \
  adam-mcp-server
```

### Ejecución con Volumen para Conversaciones
```bash
docker run -d --name adam-server \
  -p 8080:8080 \
  -v $(pwd)/conversations:/app/conversations \
  -e CLAUDE_API_KEY=tu_api_key_aqui \
  adam-mcp-server
```

## Comandos de Gestión

### Ver logs del contenedor
```bash
docker logs adam-server
```

### Ver logs en tiempo real
```bash
docker logs -f adam-server
```

### Detener el contenedor
```bash
docker stop adam-server
```

### Iniciar el contenedor detenido
```bash
docker start adam-server
```

### Remover el contenedor
```bash
docker rm adam-server
```

### Acceder al contenedor
```bash
docker exec -it adam-server /bin/bash
```

## Variables de Entorno

| Variable | Descripción | Requerido | Valor por defecto |
|----------|-------------|-----------|-------------------|
| `CLAUDE_API_KEY` | API Key de Claude | Sí | - |
| `MCP_PORT` | Puerto del servidor MCP | No | 8080 |
| `LOG_LEVEL` | Nivel de logging | No | Information |

## Ejemplo Completo

```bash
# Construir la imagen
docker build -t adam-mcp-server .

# Ejecutar con todas las configuraciones
docker run -d \
  --name adam-server \
  -p 8080:8080 \
  -v $(pwd)/conversations:/app/conversations \
  -e CLAUDE_API_KEY=sk-ant-api03-xxxxxxxxxxxx \
  -e MCP_PORT=8080 \
  -e LOG_LEVEL=Information \
  adam-mcp-server

# Verificar que está ejecutándose
docker ps

# Ver logs
docker logs adam-server
```

## Resolución de Problemas

### El contenedor no inicia
1. Verificar que Docker está ejecutándose
2. Verificar que la API key de Claude es válida
3. Revisar los logs: `docker logs adam-server`

### No se puede acceder al servidor
1. Verificar que el puerto está expuesto correctamente
2. Verificar configuraciones de firewall
3. Verificar que el contenedor está ejecutándose: `docker ps`

### Problemas con volúmenes
1. Verificar permisos del directorio
2. Usar rutas absolutas en lugar de relativas
3. En Windows, usar formato de ruta adecuado

### Problemas específicos de Docker Compose
1. Verificar sintaxis del archivo `docker-compose.yml`
2. Asegurar que el archivo está en el directorio correcto
3. Revisar logs: `docker-compose logs adam-mcp-server`