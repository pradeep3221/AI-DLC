# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for Angular SPA
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-angular-starter .
# Run:     docker run -p 4200:80 ai-dlc-angular-starter
# ---------------------------------------------------------------------------

FROM node:20-alpine AS build
WORKDIR /app

COPY package.json package-lock.json* ./
RUN npm ci

COPY . .
RUN npm run build -- --configuration=production

# ---------------------------------------------------------------------------
FROM nginx:alpine AS runtime

COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist/ai-dlc-angular-starter/browser /usr/share/nginx/html

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=3s \
    CMD wget -qO- http://localhost/ || exit 1
