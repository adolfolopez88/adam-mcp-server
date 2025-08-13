# 🤝 Guía de Contribución

¡Gracias por tu interés en contribuir a Adam MCP Server! Esta guía te ayudará a empezar.

## 📋 Tabla de Contenidos

- [Código de Conducta](#código-de-conducta)
- [¿Cómo puedo contribuir?](#cómo-puedo-contribuir)
- [Configuración del Entorno de Desarrollo](#configuración-del-entorno-de-desarrollo)
- [Proceso de Pull Request](#proceso-de-pull-request)
- [Guías de Estilo](#guías-de-estilo)
- [Reportar Bugs](#reportar-bugs)
- [Sugerir Nuevas Características](#sugerir-nuevas-características)

## 📜 Código de Conducta

Este proyecto adhiere al [Contributor Covenant](https://www.contributor-covenant.org/). Al participar, se espera que mantengas este código. Por favor reporta comportamientos inaceptables.

## 🛠️ ¿Cómo puedo contribuir?

### 🐛 Reportar Bugs

Si encuentras un bug, por favor:

1. **Busca primero** en los issues existentes para evitar duplicados
2. **Usa el template de bug report** cuando crees un nuevo issue
3. **Incluye toda la información relevante**:
   - Versión del software
   - Sistema operativo
   - Pasos para reproducir
   - Comportamiento esperado vs actual
   - Logs o screenshots si es aplicable

### ✨ Sugerir Nuevas Características

Para sugerir una nueva característica:

1. **Busca primero** en los issues existentes
2. **Usa el template de feature request**
3. **Explica claramente**:
   - El problema que resuelve
   - La solución propuesta
   - Alternativas consideradas
   - Impacto en usuarios existentes

### 🔧 Contribuir Código

1. **Fork** el repositorio
2. **Crea una rama** para tu característica (`git checkout -b feature/AmazingFeature`)
3. **Haz commits** con mensajes descriptivos
4. **Agrega tests** si es aplicable
5. **Actualiza documentación** si es necesario
6. **Push** a tu rama (`git push origin feature/AmazingFeature`)
7. **Abre un Pull Request**

## 🏗️ Configuración del Entorno de Desarrollo

### Prerrequisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [Git](https://git-scm.com/)
- Un editor como [VS Code](https://code.visualstudio.com/) o [Visual Studio](https://visualstudio.microsoft.com/)

### Configuración Local

```bash
# 1. Fork y clonar el repositorio
git clone https://github.com/TU-USUARIO/adam-mcp-server.git
cd adam-mcp-server

# 2. Configurar variables de entorno
cp .env.example .env
# Editar .env con tus valores

# 3. Restaurar dependencias
dotnet restore

# 4. Ejecutar en modo desarrollo
dotnet run --project AdamMCPServer

# 5. Verificar que funciona
curl http://localhost:8080/api/mcp/health
```

### Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests con cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Ejecutar con Docker

```bash
# Construir imagen local
docker build -t adam-mcp-server-dev .

# Ejecutar con Docker Compose
docker-compose up -d

# Ver logs
docker-compose logs -f
```

## 🔄 Proceso de Pull Request

### Antes de enviar un PR

- [ ] Los tests pasan (`dotnet test`)
- [ ] El código está formateado (`dotnet format`)
- [ ] Se agregó documentación si es necesario
- [ ] Se actualizó el CHANGELOG.md si aplica
- [ ] El código sigue las guías de estilo del proyecto

### Template de PR

```markdown
## Descripción
Breve descripción de los cambios realizados.

## Tipo de cambio
- [ ] Bug fix (cambio que corrige un issue)
- [ ] Nueva característica (cambio que agrega funcionalidad)
- [ ] Breaking change (cambio que podría romper funcionalidad existente)
- [ ] Documentación (cambios solo en documentación)

## ¿Cómo se ha probado?
Describe las pruebas realizadas para verificar los cambios.

## Checklist
- [ ] Los tests pasan
- [ ] Código auto-review realizado
- [ ] Comentarios agregados en código complejo
- [ ] Documentación actualizada
- [ ] No hay warnings de compilación
```

## 📝 Guías de Estilo

### Código C#

- Sigue las [convenciones de C#](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions)
- Usa `dotnet format` para formateo automático
- Longitud máxima de línea: 120 caracteres
- Usa nombres descriptivos para variables y métodos
- Agrega XML comments para APIs públicas

```csharp
/// <summary>
/// Extrae contenido de una URL específica
/// </summary>
/// <param name="url">URL a procesar</param>
/// <returns>Contenido extraído como string</returns>
public async Task<string> ExtractContentFromUrlAsync(string url)
{
    // Implementación...
}
```

### Commits

Usa [Conventional Commits](https://www.conventionalcommits.org/):

```
tipo(scope): descripción

[cuerpo opcional]

[footer opcional]
```

**Tipos:**
- `feat`: Nueva característica
- `fix`: Corrección de bug
- `docs`: Cambios en documentación
- `style`: Cambios de formato (no afectan funcionalidad)
- `refactor`: Refactoring de código
- `test`: Agregar o modificar tests
- `chore`: Tareas de mantenimiento

**Ejemplos:**
```
feat(api): add new endpoint for bulk processing
fix(scraper): handle XPath node-set errors gracefully
docs(readme): update installation instructions
```

### Documentación

- Usa Markdown para documentación
- Incluye ejemplos de código cuando sea relevante
- Mantén el README.md actualizado
- Agrega documentación inline para código complejo

## 🐛 Reportar Bugs

### Template de Bug Report

```markdown
**Descripción del Bug**
Descripción clara y concisa del bug.

**Pasos para Reproducir**
1. Ve a '...'
2. Haz click en '...'
3. Desplázate hacia '...'
4. Ve el error

**Comportamiento Esperado**
Descripción clara de lo que esperabas que pasara.

**Screenshots**
Si aplica, agrega screenshots para explicar el problema.

**Información del Entorno:**
 - OS: [e.g. Windows 11, Ubuntu 20.04]
 - Versión de .NET: [e.g. 9.0]
 - Versión del proyecto: [e.g. 1.0.0]
 - Docker: [e.g. 20.10.7]

**Contexto Adicional**
Agrega cualquier contexto adicional sobre el problema.
```

## ✨ Sugerir Nuevas Características

### Template de Feature Request

```markdown
**¿Tu feature request está relacionado con un problema?**
Descripción clara y concisa del problema.

**Describe la solución que te gustaría**
Descripción clara y concisa de lo que quieres que pase.

**Describe alternativas que has considerado**
Descripción clara y concisa de soluciones alternativas.

**Contexto adicional**
Agrega cualquier contexto o screenshots adicionales.
```

## 🏷️ Issues y Labels

Usamos estas labels para organizar issues:

- `bug`: Algo no está funcionando
- `enhancement`: Nueva característica o request
- `documentation`: Mejoras o adiciones a documentación
- `good first issue`: Bueno para contributors nuevos
- `help wanted`: Se busca ayuda extra
- `question`: Información adicional es requerida
- `wontfix`: Esto no será trabajado

## 🙏 Reconocimiento

Los contributors serán reconocidos en:

- README.md
- Release notes
- Contributors page

## 📞 ¿Necesitas Ayuda?

Si tienes preguntas sobre cómo contribuir:

1. Revisa esta guía y la documentación
2. Busca en issues existentes
3. Crea un nuevo issue con la label `question`
4. Contacta a los mantenedores

¡Gracias por contribuir a Adam MCP Server! 🎉