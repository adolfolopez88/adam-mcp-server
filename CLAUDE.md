# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is an MCP (Model Context Protocol) server project named "Adam" that will be built using .NET SDK. The server's main functionality is to:

1. Connect to Claude's API
2. Accept URLs from clients
3. Search and extract information from websites
4. Provide incremental functionality additions over time

## Project Structure

Currently a minimal project structure with:
- `instrucciones.md` - Spanish language project requirements and problem statement

## Technology Stack

- **.NET SDK**: Primary development framework
- **MCP .NET SDK**: For Model Context Protocol implementation
- **Claude API**: Integration for AI capabilities
- **Web Scraping**: Functionality to extract information from provided URLs

## Development Setup

### Prerequisites
- .NET SDK (latest LTS version recommended)
- MCP .NET SDK package
- Claude API credentials

### Project Initialization Commands
```bash
# Create new .NET console application
dotnet new console -n AdamMCPServer

# Add MCP SDK package (when available for .NET)
dotnet add package ModelContextProtocol.NET

# Add HTTP client packages for web scraping
dotnet add package HtmlAgilityPack
dotnet add package Microsoft.Extensions.Http

# Build the project
dotnet build

# Run the server
dotnet run
```

## Core Functionality Requirements

### 1. MCP Server Implementation
- Implement MCP protocol handlers
- Define tools for web content extraction
- Handle client connections and requests

### 2. Claude API Integration
- Configure API client with authentication
- Handle API requests and responses
- Manage rate limiting and error handling

### 3. Web Content Extraction
- Accept URLs as input parameters
- Fetch web page content
- Parse and extract relevant information
- Return structured data to clients

## Development Commands

```bash
# Build and run
dotnet run

# Build for release
dotnet build --configuration Release

# Run tests (when implemented)
dotnet test
```

## Language Preference

The existing documentation (`instrucciones.md`) is in Spanish, indicating the project team may prefer Spanish language documentation, though code should follow English naming conventions as per standard practice.