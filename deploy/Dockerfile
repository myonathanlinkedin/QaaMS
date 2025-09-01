# Multi-stage build for QaaMS API
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

# Create non-root user
RUN adduser --disabled-password --gecos "" appuser

# Copy published binaries
COPY --from=build /app/publish .

# Set ownership
RUN chown -R appuser:appuser /app
USER appuser

# Expose ports
EXPOSE 80
EXPOSE 5000

# Environment variables
ENV ASPNETCORE_URLS=http://+:80;https://+:5000
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost/health || exit 1

ENTRYPOINT ["dotnet", "QaaMS.Api.dll"]

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/QaaMS.Api/QaaMS.Api.csproj", "src/QaaMS.Api/"]
COPY ["src/QaaMS.Core/QaaMS.Core.csproj", "src/QaaMS.Core/"]

# Restore dependencies
RUN dotnet restore "src/QaaMS.Api/QaaMS.Api.csproj"

# Copy source code
COPY . .

# Build and publish
WORKDIR "/src/src/QaaMS.Api"
RUN dotnet build "QaaMS.Api.csproj" -c Release -o /app/build
RUN dotnet publish "QaaMS.Api.csproj" -c Release -o /app/publish
