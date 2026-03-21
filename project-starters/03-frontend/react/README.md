# React Frontend

React single-page application (SPA) projects for the AI-DLC Framework.

## Project Types
| Folder | Description |
|--------|-------------|
| `greenfield/` | New development with React 18 + Vite |
| `legacy-modernization/` | jQuery / legacy React → modern React migration |
| `digital-transformation/` | Adding modern SPA to existing systems |
| `cloud-migration/` | Deploying React apps to cloud |

## Greenfield Starters

### Standard SPA — [`greenfield/starter/`](greenfield/starter/)

A ready-to-run React 18 SPA scaffold powered by Vite.

```bash
cd greenfield/starter
npm install
npm run dev      # http://localhost:5173
```

#### Features
- React 18 with TypeScript
- Vite dev server & build
- React Router v6
- Vitest + Testing Library
- ESLint with TypeScript & React plugins
- Dockerfile + nginx production image
- Environment variable support (`.env.example`)

### Micro-Frontend — [`greenfield/starter-mfe/`](greenfield/starter-mfe/)

Module Federation setup with a **shell** host and **remote-features** micro-frontend.

```bash
cd greenfield/starter-mfe/shell
npm install
npm run dev      # host shell

cd ../remote-features
npm install
npm run dev      # remote module
```

#### Features
- Module Federation (Vite or Webpack 5)
- Independent build & deploy per remote
- Shared React runtime
- Shell routing with lazy-loaded remotes
