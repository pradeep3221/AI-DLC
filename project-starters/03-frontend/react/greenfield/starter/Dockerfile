# ---------------------------------------------------------------------------
# Multi-stage Dockerfile for React (Vite) frontend
# ---------------------------------------------------------------------------
# Build:   docker build -t ai-dlc-react-starter .
# Run:     docker run -p 8080:80 ai-dlc-react-starter
# ---------------------------------------------------------------------------

FROM node:20-slim AS builder
WORKDIR /app

COPY package.json package-lock.json* ./
RUN npm ci

COPY . .
RUN npm run build

# ---------------------------------------------------------------------------
FROM nginx:alpine AS runtime

COPY --from=builder /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80

HEALTHCHECK --interval=30s --timeout=3s \
    CMD wget -qO- http://localhost/ || exit 1
