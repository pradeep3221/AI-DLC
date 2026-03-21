// components/PromptSelector.tsx

import React, { useEffect, useState } from 'react';
import promptEngineApi, { PromptDefinition } from '../services/promptEngineApi';

interface PromptSelectorProps {
  onSelect: (templatePath: string) => void;
}

const COMMON_PROMPTS = [
  { path: 'sdlc/development/code-generation-dotnet.yaml', label: '.NET/C# Service' },
  { path: 'languages/python/code-generation-python.yaml', label: 'Python FastAPI' },
  { path: 'languages/typescript/code-generation-ts.yaml', label: 'TypeScript Backend' },
  { path: 'sdlc/testing/unit-test-generation.md', label: 'Unit Tests' },
  { path: 'sdlc/architecture/system-design.md', label: 'System Design' },
  { path: 'sdlc/requirements/user-story-generation.md', label: 'User Stories' }
];

export default function PromptSelector({ onSelect }: PromptSelectorProps) {
  const [recent, setRecent] = useState<string[]>([]);

  useEffect(() => {
    // Load recently used prompts from localStorage
    const saved = localStorage.getItem('recentPrompts');
    if (saved) {
      setRecent(JSON.parse(saved));
    }
  }, []);

  const handleSelect = (path: string) => {
    onSelect(path);
    
    // Save to recent
    const updated = [path, ...recent.filter(p => p !== path)].slice(0, 5);
    localStorage.setItem('recentPrompts', JSON.stringify(updated));
    setRecent(updated);
  };

  return (
    <div className="prompt-selector">
      <div className="selector-section">
        <h3>⭐ Common Prompts</h3>
        <div className="prompt-buttons">
          {COMMON_PROMPTS.map(item => (
            <button
              key={item.path}
              className="prompt-button"
              onClick={() => handleSelect(item.path)}
            >
              {item.label}
            </button>
          ))}
        </div>
      </div>

      {recent.length > 0 && (
        <div className="selector-section">
          <h3>🕐 Recently Used</h3>
          <div className="prompt-buttons">
            {recent.map(path => (
              <button
                key={path}
                className="prompt-button recent"
                onClick={() => handleSelect(path)}
              >
                {path.split('/').pop()}
              </button>
            ))}
          </div>
        </div>
      )}

      <div className="selector-section">
        <h3>🔍 Browse All</h3>
        <button className="browse-button" onClick={() => window.location.href = '/library'}>
          → Explore Prompt Library
        </button>
      </div>
    </div>
  );
}
