# React + Vite + TypeScript Starter

Modern React 18 SPA with Vite, TypeScript strict mode, Vitest, and React Testing Library.

## Quick Start

```bash
npm install
npm run dev
```

Open [http://localhost:5173](http://localhost:5173).

## Project Structure

```
├── Dockerfile
├── nginx.conf
├── vite.config.ts
├── package.json
├── .env.example
├── src/
│   ├── main.tsx
│   ├── App.tsx
│   ├── pages/
│   │   ├── HomePage.tsx
│   │   └── NotFoundPage.tsx
│   ├── hooks/useFeatures.ts        # Cancel-safe data fetching hook
│   ├── services/api.ts             # Typed API client
│   ├── types/feature.ts
│   └── styles/
└── src/test/
    ├── setup.ts
    └── App.test.tsx
```

## Key Features

- **React 18** with functional components and hooks
- **Vite 5** for fast dev server and optimised builds
- **TypeScript strict mode**
- **`@` path alias** configured in Vite
- **API proxy** to `localhost:8000` in dev mode
- **Vitest** with jsdom, React Testing Library, coverage-v8
- **Security headers** in production nginx.conf

## Environment Variables

Copy `.env.example` to `.env` and adjust:

```
VITE_API_URL=http://localhost:8000
```

## Running Tests

```bash
npm test
```

## Docker

```bash
docker build -t aidlc-react .
docker run -p 3000:80 aidlc-react
```

## Conventions

This starter follows the [AI-DLC Frontend Guide](../../../README.md).
