// components/PromptPreview.tsx

import React from 'react';

interface PromptPreviewProps {
  prompt: string;
  tool: string;
  onCopy: () => void;
  onDownload: () => void;
  copied: boolean;
}

export default function PromptPreview({
  prompt,
  tool,
  onCopy,
  onDownload,
  copied
}: PromptPreviewProps) {
  const tokenEstimate = Math.ceil(prompt.length / 4);

  return (
    <div className="prompt-preview">
      <div className="preview-header">
        <h2>📋 Generated Prompt</h2>
        <div className="preview-info">
          <span className="tool-badge">{tool}</span>
          <span className="token-estimate">~{tokenEstimate:,} tokens</span>
        </div>
      </div>

      <div className="preview-content">
        <pre>{prompt}</pre>
      </div>

      <div className="preview-actions">
        <button onClick={onCopy} className={`action-button ${copied ? 'copied' : ''}`}>
          {copied ? '✓ Copied!' : '📋 Copy to Clipboard'}
        </button>
        <button onClick={onDownload} className="action-button">
          💾 Download
        </button>
        <button
          onClick={() => {
            // Open AI tool with prompt
            const aiTools: Record<string, string> = {
              'gpt-4': 'https://chat.openai.com',
              'claude-3': 'https://claude.ai',
              copilot: 'vscode://github.copilot.copilot/chat',
              cursor: 'cursor://chat'
            };
            window.open(aiTools[tool] || '#');
          }}
          className="action-button primary"
        >
          → Open in {tool.charAt(0).toUpperCase() + tool.slice(1)}
        </button>
      </div>

      <div className="preview-tips">
        <p>
          💡 <strong>Tip:</strong> Copy the prompt and paste it into your AI tool, or click "Open" to launch directly.
        </p>
      </div>
    </div>
  );
}
