# 💬 Directorio de Conversaciones

Este directorio contiene las exportaciones de conversaciones generadas durante el desarrollo del proyecto Adam MCP Server.

## 📋 Contenido

Las conversaciones están organizadas por instrucción ejecutada:

- `conversation_export_instruction2.md` - Exportación de conversación para instrucción 2
- `conversation_export_instruction3.md` - Exportación de conversación para instrucción 3
- `conversation_export_instruction4.md` - Exportación de conversación para instrucción 4
- `conversation_export_instruction5.md` - Exportación de conversación para instrucción 5
- ... (y más según se vayan ejecutando)

## 🔒 Privacidad

**IMPORTANTE**: Este directorio está configurado en `.gitignore` para excluir archivos de conversación del repositorio público por razones de privacidad.

Solo se incluye este README.md para documentar el propósito del directorio.

## 📁 Estructura Local

Localmente, este directorio puede contener:

```
conversations/
├── README.md                          # Este archivo (incluido en repo)
├── conversation_export_instruction1.md # Excluido del repo
├── conversation_export_instruction2.md # Excluido del repo
├── conversation_export_instruction3.md # Excluido del repo
└── ...                               # Más archivos excluidos
```

## 🛠️ Configuración

El directorio de conversaciones se monta como volumen en Docker:

```yaml
# docker-compose.yml
volumes:
  - ./conversations:/app/conversations
```

Esto permite que las conversaciones persistan entre reinicios del contenedor.

## 📝 Formato de Archivos

Los archivos de conversación siguen este formato:

```markdown
# Conversación - Instrucción X: [Título]

**Fecha:** YYYY-MM-DD
**Tarea:** [Descripción de la tarea]

## Contexto Inicial
[Descripción del contexto]

## Proceso Ejecutado
[Pasos realizados]

## Archivos Modificados/Creados
[Lista de archivos]

## Estado Final
[Resultado de la tarea]
```

## 🔄 Comando Export

Para exportar una conversación, usa el comando `/export` durante la sesión de Claude Code.

## 🗃️ Mantenimiento

- Los archivos de conversación son generados automáticamente
- Se recomienda revisar periódicamente y archivar conversaciones antiguas
- Mantener solo las conversaciones relevantes para el desarrollo actual