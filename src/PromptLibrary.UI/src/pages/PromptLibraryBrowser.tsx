// pages/PromptLibraryBrowser.tsx
// Browse and search the entire prompt library

import React, { useState } from 'react';
import promptEngineApi, { PromptDefinition } from '../services/promptEngineApi';
import '../styles/PromptLibraryBrowser.css';

export default function PromptLibraryBrowser() {
  const [searchTerm, setSearchTerm] = useState('');
  const [results, setResults] = useState<PromptDefinition[]>([]);
  const [isSearching, setIsSearching] = useState(false);
  const [selectedPrompt, setSelectedPrompt] = useState<PromptDefinition | null>(null);

  const handleSearch = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSearching(true);
    try {
      const prompts = await promptEngineApi.searchPrompts(searchTerm);
      setResults(prompts);
    } catch (error) {
      console.error('Search failed:', error);
    } finally {
      setIsSearching(false);
    }
  };

  return (
    <div className="library-browser">
      <div className="browser-header">
        <h1>📚 Prompt Library Browser</h1>
        <p>Discover and explore 50+ production-ready prompts</p>

        <form onSubmit={handleSearch} className="search-form">
          <input
            type="text"
            placeholder="Search prompts by name, description, tags..."
            value={searchTerm}
            onChange={e => setSearchTerm(e.target.value)}
          />
          <button type="submit" disabled={isSearching}>
            {isSearching ? '⏳ Searching...' : '🔍 Search'}
          </button>
        </form>
      </div>

      <div className="browser-layout">
        {/* Results List */}
        <div className="results-list">
          <h2>Results ({results.length})</h2>
          {results.length === 0 ? (
            <p className="no-results">
              {searchTerm ? 'No prompts found. Try different keywords.' : 'Enter search terms above'}
            </p>
          ) : (
            results.map(prompt => (
              <div
                key={prompt.id}
                className={`result-item ${selectedPrompt?.id === prompt.id ? 'selected' : ''}`}
                onClick={() => setSelectedPrompt(prompt)}
              >
                <h3>{prompt.name}</h3>
                <p>{prompt.description}</p>
                <div className="tags">
                  {prompt.tags.map(tag => (
                    <span key={tag} className="tag">
                      {tag}
                    </span>
                  ))}
                </div>
                <span className="version">v{prompt.version}</span>
              </div>
            ))
          )}
        </div>

        {/* Details Panel */}
        <div className="details-panel">
          {selectedPrompt ? (
            <>
              <h2>{selectedPrompt.name}</h2>
              <p className="description">{selectedPrompt.description}</p>

              <section>
                <h3>Parameters</h3>
                {selectedPrompt.parameters.length === 0 ? (
                  <p>No parameters required</p>
                ) : (
                  <ul className="parameters-list">
                    {selectedPrompt.parameters.map(param => (
                      <li key={param.name}>
                        <code>{param.name}</code>
                        <span className={`required ${param.required ? 'yes' : 'no'}`}>
                          {param.required ? '(required)' : '(optional)'}
                        </span>
                        <p>{param.description}</p>
                      </li>
                    ))}
                  </ul>
                )}
              </section>

              <section>
                <h3>Metadata</h3>
                <dl>
                  <dt>ID</dt>
                  <dd>
                    <code>{selectedPrompt.id}</code>
                  </dd>
                  <dt>Version</dt>
                  <dd>{selectedPrompt.version}</dd>
                  <dt>Tags</dt>
                  <dd>{selectedPrompt.tags.join(', ')}</dd>
                </dl>
              </section>

              <button className="use-button" onClick={() => window.location.href = `/builder?template=${selectedPrompt.id}`}>
                → Use This Prompt
              </button>
            </>
          ) : (
            <div className="empty-state">
              <p>👈 Select a prompt to view details</p>
            </div>
          )}
        </div>
      </div>
    </div>
  );
}
