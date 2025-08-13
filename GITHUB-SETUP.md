# 🚀 Guía Completa de Configuración de GitHub

Esta guía te ayudará a configurar el repositorio de GitHub para Adam MCP Server.

## 📋 Pasos de Configuración

### 1. 🔧 Preparación Local

Antes de subir a GitHub, asegúrate de que todo esté configurado localmente:

```bash
# Verificar que todos los archivos están en su lugar
ls -la

# Verificar .gitignore
cat .gitignore

# Configurar variables de entorno locales
cp .env.example .env
# Editar .env con tus valores reales (NO committear este archivo)
```

### 2. 🗂️ Crear Repositorio en GitHub

1. **Ve a GitHub** y haz click en "New repository"
2. **Nombre del repositorio**: `adam-mcp-server`
3. **Descripción**: "MCP Server with Claude AI integration for intelligent web scraping"
4. **Visibilidad**: Público o Privado (según tu preferencia)
5. **NO marques** "Initialize with README" (ya tenemos uno)
6. **Haz click en** "Create repository"

### 3. 📤 Subir Código al Repositorio

```bash
# Inicializar repositorio Git (si no está inicializado)
git init

# Agregar origin remoto (reemplaza TU-USUARIO con tu username)
git remote add origin https://github.com/TU-USUARIO/adam-mcp-server.git

# Verificar archivos a committear
git status

# Agregar todos los archivos (excepto los del .gitignore)
git add .

# Crear el commit inicial
git commit -m "feat: initial commit with complete Adam MCP Server

- ✨ MCP server implementation with .NET 9
- 🌐 REST API with Swagger documentation  
- 🐳 Docker containerization with security best practices
- 🤖 Claude AI integration for content processing
- 🔍 Robust web scraping with XPath error handling
- 📖 Comprehensive documentation and examples
- 🔧 GitHub workflows and templates
- ⚙️ Environment configuration examples"

# Subir a GitHub
git branch -M main
git push -u origin main
```

### 4. 🔐 Configurar Secrets del Repositorio

Para que los workflows de GitHub Actions funcionen, necesitas configurar estos secrets:

1. **Ve a tu repositorio en GitHub**
2. **Settings** → **Secrets and variables** → **Actions**
3. **Agregar estos secrets**:

| Secret | Descripción | Valor |
|--------|-------------|--------|
| `DOCKER_USERNAME` | Tu username de Docker Hub | tu_docker_username |
| `DOCKER_PASSWORD` | Tu token de Docker Hub | tu_docker_token |
| `CLAUDE_API_KEY` | Tu API key de Claude (para tests) | sk-ant-api03-... |

### 5. 🏷️ Configurar Labels del Repositorio

Ve a **Issues** → **Labels** y agrega estos labels:

```
bug (color: d73a4a) - Something isn't working
documentation (color: 0075ca) - Improvements or additions to documentation  
enhancement (color: a2eeef) - New feature or request
good first issue (color: 7057ff) - Good for newcomers
help wanted (color: 008672) - Extra attention is needed
question (color: d876e3) - Further information is requested
wontfix (color: ffffff) - This will not be worked on
```

### 6. 🔧 Configurar Branch Protection

1. **Ve a Settings** → **Branches**
2. **Add rule para main branch**:
   - ✅ Require a pull request before merging
   - ✅ Require status checks to pass before merging
   - ✅ Require branches to be up to date before merging
   - ✅ Include administrators

### 7. 📊 Habilitar GitHub Pages (Opcional)

Para documentación automática:

1. **Settings** → **Pages**
2. **Source**: Deploy from a branch
3. **Branch**: main / docs (si tienes carpeta docs)

## 🔄 Workflows Automatizados

Los workflows incluidos proporcionan:

### 🧪 CI/CD Pipeline (`.github/workflows/ci.yml`)

- **Testing**: Ejecuta tests automáticamente
- **Building**: Construye la aplicación
- **Docker**: Construye y testea imagen Docker
- **Security**: Escaneo de vulnerabilidades con Trivy
- **Release**: Deployment automático en push a main

### 🚀 Release Automático

Cada push a `main` generará automáticamente:

- ✅ Nueva release con version date-based
- 🐳 Docker image en Docker Hub
- 📋 Release notes automáticas

## 📝 Templates Incluidos

### Issues Templates

- **🐛 Bug Report**: Template estructurado para reportar bugs
- **✨ Feature Request**: Template para sugerir nuevas características

### Pull Request Template

- **📋 Checklist completo** para reviews
- **🔍 Secciones organizadas** para diferentes tipos de cambios
- **🧪 Testing guidelines** y deployment notes

## 🔐 Configuración de Seguridad

### Variables de Entorno

```bash
# ❌ NUNCA committear
CLAUDE_API_KEY=sk-ant-api03-real-key

# ✅ Usar en repositorio
CLAUDE_API_KEY=sk-ant-api03-YOUR_API_KEY_HERE
```

### .gitignore Robusto

El `.gitignore` incluido protege:

- ✅ API keys y secrets
- ✅ Archivos de build
- ✅ Configuraciones locales
- ✅ Conversaciones privadas
- ✅ Cache y logs

## 🤝 Configuración de Colaboración

### Para Contribuidores

```bash
# Fork del repositorio
# Clonar tu fork
git clone https://github.com/TU-USUARIO/adam-mcp-server.git

# Agregar upstream
git remote add upstream https://github.com/OWNER/adam-mcp-server.git

# Crear rama para feature
git checkout -b feature/nueva-caracteristica

# Hacer cambios y push
git push origin feature/nueva-caracteristica

# Crear Pull Request en GitHub
```

### Para Mantenedores

```bash
# Agregar colaboradores en Settings → Collaborators
# Configurar team permissions
# Review y merge PRs
```

## 📊 Monitoring y Analytics

### GitHub Insights

- **Traffic**: Ver visitantes y clones
- **Commits**: Actividad de desarrollo
- **Issues/PRs**: Métricas de colaboración

### Docker Hub

- **Pulls**: Descargas de la imagen
- **Stars**: Popularidad del proyecto

## 🔗 URLs Importantes

Después de la configuración, tendrás:

- **📦 Repositorio**: `https://github.com/TU-USUARIO/adam-mcp-server`
- **🐳 Docker**: `https://hub.docker.com/r/TU-USUARIO/adam-mcp-server`
- **📋 Issues**: `https://github.com/TU-USUARIO/adam-mcp-server/issues`
- **🔄 Actions**: `https://github.com/TU-USUARIO/adam-mcp-server/actions`
- **📊 Insights**: `https://github.com/TU-USUARIO/adam-mcp-server/pulse`

## ✅ Checklist Final

- [ ] Repositorio creado en GitHub
- [ ] Código subido con commit inicial
- [ ] Secrets configurados para Actions
- [ ] Labels agregadas para issues
- [ ] Branch protection configurada
- [ ] README.md actualizado con URLs correctas
- [ ] Docker Hub repository creado
- [ ] Primera release generada automáticamente
- [ ] Documentación verificada
- [ ] Links de badges actualizados

## 🎉 ¡Listo!

Tu repositorio Adam MCP Server está completamente configurado y listo para:

- 🤝 Recibir contribuciones
- 🚀 Deployments automáticos
- 🐛 Issue tracking
- 📈 Crecimiento del proyecto

¡Comparte tu repositorio con la comunidad y comienza a recibir feedback!