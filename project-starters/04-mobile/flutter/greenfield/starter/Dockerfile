# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for Flutter Web
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-flutter-starter .
# Run:     docker run -p 8080:80 ai-dlc-flutter-starter
# ---------------------------------------------------------------------------
# Note: This Dockerfile builds the Flutter project as a **web** application
# for preview/demo purposes. For Android/iOS builds, use the Flutter CLI
# directly or a CI service like Codemagic / GitHub Actions.
# ---------------------------------------------------------------------------

FROM ghcr.io/cirruslabs/flutter:3.24.0 AS builder
WORKDIR /app

COPY pubspec.yaml pubspec.lock* ./
RUN flutter pub get

COPY . .
RUN flutter build web --release

# ---------------------------------------------------------------------------
FROM nginx:alpine AS runtime

COPY --from=builder /app/build/web /usr/share/nginx/html

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
