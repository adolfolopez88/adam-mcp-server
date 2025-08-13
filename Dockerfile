# Use the official .NET SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution file
COPY Adam.sln .

# Copy project file
COPY AdamMCPServer/AdamMCPServer.csproj AdamMCPServer/

# Restore dependencies
RUN dotnet restore AdamMCPServer/AdamMCPServer.csproj

# Copy source code
COPY AdamMCPServer/ AdamMCPServer/

# Build the application
RUN dotnet build AdamMCPServer/AdamMCPServer.csproj -c Release -o /app/build

# Publish the application
RUN dotnet publish AdamMCPServer/AdamMCPServer.csproj -c Release -o /app/publish

# Use the official .NET runtime image for running
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Create a non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Copy published application
COPY --from=build /app/publish .

# Create conversations directory and set proper ownership
RUN mkdir -p /app/conversations

# Set proper file permissions for security
RUN chmod 755 /app/AdamMCPServer.dll && \
    chmod 644 /app/*.json && \
    chmod 755 /app/conversations && \
    chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose port (adjust if needed)
EXPOSE 8080

# Set entry point
ENTRYPOINT ["dotnet", "AdamMCPServer.dll"]