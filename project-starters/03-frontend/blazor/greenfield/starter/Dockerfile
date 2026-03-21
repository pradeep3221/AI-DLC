# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for Blazor WebAssembly PWA
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-blazor-pwa .
# Run:     docker run -p 5200:80 ai-dlc-blazor-pwa
# ---------------------------------------------------------------------------

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY AiDlc.BlazorPwa.sln ./
COPY src/AiDlc.BlazorPwa/AiDlc.BlazorPwa.csproj src/AiDlc.BlazorPwa/
COPY tests/AiDlc.BlazorPwa.Tests/AiDlc.BlazorPwa.Tests.csproj tests/AiDlc.BlazorPwa.Tests/
RUN dotnet restore

COPY . .
RUN dotnet publish src/AiDlc.BlazorPwa/AiDlc.BlazorPwa.csproj \
    -c Release -o /app/publish --no-restore

# ---------------------------------------------------------------------------
FROM nginx:alpine AS runtime

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=3s \
    CMD wget -qO- http://localhost/ || exit 1
