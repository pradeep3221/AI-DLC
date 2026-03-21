# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for .NET 8 API
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-dotnet-starter .
# Run:     docker run -p 8080:8080 ai-dlc-dotnet-starter
# ---------------------------------------------------------------------------

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution & project files first (layer-cache restore)
COPY AiDlc.Starter.sln ./
COPY src/AiDlc.Starter.API/AiDlc.Starter.API.csproj src/AiDlc.Starter.API/
COPY tests/AiDlc.Starter.Tests/AiDlc.Starter.Tests.csproj tests/AiDlc.Starter.Tests/
RUN dotnet restore

# Copy everything and build
COPY . .
RUN dotnet publish src/AiDlc.Starter.API/AiDlc.Starter.API.csproj \
    -c Release -o /app/publish --no-restore

# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Non-root user for security
RUN adduser --disabled-password --gecos "" appuser
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

HEALTHCHECK --interval=30s --timeout=3s \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "AiDlc.Starter.API.dll"]
