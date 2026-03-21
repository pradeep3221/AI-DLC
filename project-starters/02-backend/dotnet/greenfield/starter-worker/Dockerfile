# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for .NET 8 Worker Service
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-worker .
# Run:     docker run ai-dlc-worker
# ---------------------------------------------------------------------------

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY AiDlc.Worker.sln ./
COPY src/AiDlc.Worker/AiDlc.Worker.csproj src/AiDlc.Worker/
COPY tests/AiDlc.Worker.Tests/AiDlc.Worker.Tests.csproj tests/AiDlc.Worker.Tests/
RUN dotnet restore

COPY . .
RUN dotnet publish src/AiDlc.Worker/AiDlc.Worker.csproj \
    -c Release -o /app/publish --no-restore

# ---------------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --gecos "" appuser
USER appuser

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "AiDlc.Worker.dll"]
