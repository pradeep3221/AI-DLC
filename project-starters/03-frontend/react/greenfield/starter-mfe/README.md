# Micro Frontend (MFE) Template — AI-DLC Framework

This template demonstrates a **Webpack 5 Module Federation** micro frontend architecture with:

| App | Port | Role |
|-----|------|------|
| `shell/` | 3000 | Host — owns layout, routing, auth |
| `remote-features/` | 3001 | Remote MFE — loaded at runtime |

## Architecture

```
┌──────────────────────────────────────────┐
│  Shell (Host)  :3000                     │
│  ┌───────────┐  ┌──────────────────────┐ │
│  │ Home Page │  │ <RemoteFeatures />   │ │
│  └───────────┘  │  (lazy import from   │ │
│                 │   features_mfe)       │ │
│                 └──────────────────────┘ │
└──────────────────────────────────────────┘
         ▲ Module Federation
┌──────────────────────────────────────────┐
│  Remote: features_mfe  :3001             │
│  Exposes: ./FeaturesApp                  │
│  Can also run standalone                 │
└──────────────────────────────────────────┘
```

## Quick Start

```bash
# Terminal 1 — Start the remote MFE
cd remote-features
npm install
npm start          # http://localhost:3001

# Terminal 2 — Start the shell
cd shell
npm install
npm start          # http://localhost:3000
```

## Key Concepts

### Shared Dependencies
React, ReactDOM, and React Router are declared as **singletons** in both webpack configs, so only one copy is loaded at runtime.

### Adding a New Remote MFE
1. Create a new folder (e.g., `remote-dashboard/`)
2. Configure `ModuleFederationPlugin` with `exposes`
3. Add a corresponding `remotes` entry in the shell's webpack config
4. Declare TypeScript types in `shell/src/remotes.d.ts`
5. Lazy-load the remote in the shell's router

### Independent Deployment
Each MFE is built and deployed independently. The shell references remotes by URL, so you can update a remote without redeploying the shell.

## Production Considerations
- Use **dynamic remotes** (runtime config) instead of hardcoded URLs
- Add **error boundaries** around remote components
- Configure **CDN** for `remoteEntry.js` files
- Implement **versioning strategy** for shared deps
- Add **health checks** per MFE
