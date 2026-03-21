// pages/PromptBuilder.tsx
// Main page for building prompts

import React, { useEffect, useState } from 'react';
import { usePromptEngine } from '../hooks/usePromptEngine';
import PromptSelector from '../components/PromptSelector';
import ParameterForm from '../components/ParameterForm';
import PromptPreview from '../components/PromptPreview';
import '../styles/PromptBuilder.css';

interface PromptBuilderProps {
  selectedTemplatePath?: string;
}

export default function PromptBuilder({ selectedTemplatePath }: PromptBuilderProps) {
  const prompt = usePromptEngine(selectedTemplatePath);
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    if (selectedTemplatePath) {
      prompt.loadPrompt(selectedTemplatePath);
    }
  }, [selectedTemplatePath, prompt.loadPrompt]);

  const handleCopy = async () => {
    await prompt.copyToClipboard();
    setCopied(true);
    setTimeout(() => setCopied(false), 2000);
  };

  return (
    <div className="prompt-builder">
      <div className="builder-header">
        <h1>🚀 Prompt Builder</h1>
        <p>Compose and execute AI prompts with blocks and variables</p>
      </div>

      <div className="builder-layout">
        {/* Left Panel: Prompt Selection & Parameters */}
        <div className="builder-panel left-panel">
          <div className="panel-section">
            <h2>1. Select Prompt Template</h2>
            <PromptSelector onSelect={prompt.loadPrompt} />
          </div>

          {prompt.prompt && (
            <div className="panel-section">
              <h2>2. Configure Parameters</h2>
              <ParameterForm
                parameters={prompt.prompt.parameters}
                values={prompt.variables}
                onChange={(name, value) => prompt.setVariable(name, value)}
              />
            </div>
          )}

          {prompt.prompt && (
            <div className="panel-section">
              <h2>3. Select AI Tool</h2>
              <div className="tool-selector">
                {['gpt-4', 'claude-3', 'copilot', 'cursor'].map(tool => (
                  <button
                    key={tool}
                    className={`tool-button ${prompt.selectedTool === tool ? 'active' : ''}`}
                    onClick={() => prompt.setSelectedTool(tool)}
                  >
                    {tool.charAt(0).toUpperCase() + tool.slice(1)}
                  </button>
                ))}
              </div>
            </div>
          )}

          {prompt.prompt && (
            <button className="build-button" onClick={prompt.buildPrompt} disabled={prompt.isBuilding}>
              {prompt.isBuilding ? 'Building...' : '▶ Build Prompt'}
            </button>
          )}
        </div>

        {/* Right Panel: Preview & Output */}
        <div className="builder-panel right-panel">
          {prompt.error && (
            <div className="error-message">
              <strong>❌ Error:</strong> {prompt.error}
            </div>
          )}

          {prompt.builtPrompt ? (
            <PromptPreview
              prompt={prompt.builtPrompt}
              tool={prompt.selectedTool}
              onCopy={handleCopy}
              onDownload={prompt.downloadPrompt}
              copied={copied}
            />
          ) : !prompt.isLoading && !prompt.prompt ? (
            <div className="empty-state">
              <p>👈 Select a prompt template on the left to get started</p>
            </div>
          ) : (
            <div className="loading">
              <p>Loading...</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
