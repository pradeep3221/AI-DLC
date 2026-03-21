# Prompt Library UI

**Version**: 1.0.0  
**Status**: Production-Ready

---

## Overview

React-based web dashboard for browsing, composing, and executing prompts from the AI-DLC Prompt Library. Provides an intuitive alternative to CLI for non-technical users.

---

## Key Features

✅ **Prompt Browser**: Search and discover 50+ prompts  
✅ **Interactive Builder**: Compose prompts with visual parameter form  
✅ **Live Preview**: See formatted prompt in real-time  
✅ **Tool Support**: Format for GPT-4, Claude, Copilot, Cursor  
✅ **Copy/Download**: Export prompts to clipboard or file  
✅ **Recently Used**: Track and reuse favorite prompts  
✅ **Responsive Design**: Works on desktop and tablet

---

## Project Structure

```
src/
├── pages/
│   ├── PromptBuilder.tsx        # Main builder interface
│   └── PromptLibraryBrowser.tsx  # Search & explore
│
├── components/
│   ├── PromptSelector.tsx        # Recent & common prompts
│   ├── ParameterForm.tsx        # Dynamic parameter inputs
│   └── PromptPreview.tsx        # Built prompt display
│
├── services/
│   └── promptEngineApi.ts       # API client
│
├── hooks/
│   └── usePromptEngine.ts       # State management hook
│
└── styles/
    ├── PromptBuilder.css
    └── PromptLibraryBrowser.css
```

---

## Setup & Installation

### Prerequisites
- Node.js 18+ 
- npm or yarn

### Install Dependencies
```bash
cd src/PromptLibrary.UI
npm install
```

### Configure API Endpoint
Create `.env` file:
```env
REACT_APP_API_URL=http://localhost:5000/api
```

### Run Development Server
```bash
npm start
```

Opens at `http://localhost:3000`

---

## Key Components

### PromptBuilder
Main page for composing and building prompts.

**Features:**
- Select template from common prompts or browse library
- Dynamic parameter form based on prompt definition
- Select target AI tool (GPT-4, Claude, Copilot, Cursor)
- Live preview of formatted prompt
- Copy to clipboard or download as file

**Usage:**
```tsx
<PromptBuilder selectedTemplatePath="sdlc/development/code-generation-dotnet.yaml" />
```

### PromptLibraryBrowser
Search and explore all available prompts.

**Features:**
- Full-text search across 50+ prompts
- Filter by tags and language
- View prompt details and parameters
- Quick link to builder

### usePromptEngine Hook
Custom React hook managing prompt state and operations.

```typescript
const {
  prompt,              // Current PromptDefinition
  isLoading,           // Loading state
  variables,           // Form inputs
  builtPrompt,         // Generated prompt
  selectedTool,        // Active AI tool
  
  loadPrompt,          // Load template
  setVariable,         // Update parameter
  buildPrompt,         // Generate final prompt
  copyToClipboard,     // Copy to clipboard
  downloadPrompt,      // Download as file
  setSelectedTool      // Switch AI tool
} = usePromptEngine();
```

---

## API Integration

The UI communicates with the .NET PromptEngine API:

```
POST /api/prompts/load
POST /api/prompts/build
POST /api/prompts/format
GET  /api/prompts/search
GET  /api/tools/supported
POST /api/workflows/execute
```

See `src/services/promptEngineApi.ts` for full API definitions.

---

## Building for Production

```bash
npm run build
```

Outputs optimized production build to `build/` folder.

**Deploy with:**
```bash
npm run build && serve -s build -l 3000
```

---

## Configuration

### Environment Variables

```env
# API Configuration
REACT_APP_API_URL=http://api.example.com/api

# Feature Flags
REACT_APP_ENABLE_WORKFLOWS=true
REACT_APP_MAX_PROMPT_LENGTH=16000
```

---

## Styling

Uses vanilla CSS with component-scoped styles:
- `PromptBuilder.css` - Main builder layout
- `PromptLibraryBrowser.css` - Library browser & preview

No build tools required (uses standard Create React App).

---

## Future Enhancements

- [ ] Workflow execution UI
- [ ] Prompt version history & rollback
- [ ] Team collaboration (shared prompts)
- [ ] Performance analytics dashboard
- [ ] Custom prompt creation wizard
- [ ] Batch prompt generation
- [ ] Integration with VS Code
- [ ] Dark mode support

---

## Troubleshooting

### API Connection Failed
- Verify PromptEngine backend is running on configured port
- Check `REACT_APP_API_URL` environment variable
- CORS must be enabled on backend

### Prompts Not Loading
- Ensure prompt YAML files exist in `prompt-library/`
- Check backend logs for parsing errors
- Validate YAML syntax

---

## Development

### Run Tests
```bash
npm test
```

### Code Quality
```bash
npm run lint    # ESLint
npm run format  # Prettier
```

---

## Related Documentation

- **PromptEngine Backend**: `src/PromptEngine/README.md`
- **Prompt Library**: `prompt-library/README.md`
- **Architecture**: `prompt-library/SYSTEM-OVERVIEW.md`
