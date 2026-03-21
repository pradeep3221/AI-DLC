// hooks/usePromptEngine.ts
// Custom hook for managing prompt building and execution

import { useState, useCallback } from 'react';
import promptEngineApi, { PromptDefinition } from '../services/promptEngineApi';

interface UsePromptEngineState {
  prompt: PromptDefinition | null;
  isLoading: boolean;
  isBuilding: boolean;
  builtPrompt: string | null;
  selectedTool: string;
  variables: Record<string, string>;
  error: string | null;
}

export function usePromptEngine(initialTemplatePath?: string) {
  const [state, setState] = useState<UsePromptEngineState>({
    prompt: null,
    isLoading: false,
    isBuilding: false,
    builtPrompt: null,
    selectedTool: 'gpt-4',
    variables: {},
    error: null
  });

  // Load a prompt template
  const loadPrompt = useCallback(async (templatePath: string) => {
    setState(prev => ({ ...prev, isLoading: true, error: null }));
    try {
      const prompt = await promptEngineApi.loadPrompt(templatePath);
      setState(prev => ({ ...prev, prompt, isLoading: false }));
    } catch (error) {
      const errorMsg = error instanceof Error ? error.message : 'Unknown error';
      setState(prev => ({ ...prev, error: errorMsg, isLoading: false }));
    }
  }, []);

  // Update a variable value
  const setVariable = useCallback((name: string, value: string) => {
    setState(prev => ({
      ...prev,
      variables: { ...prev.variables, [name]: value }
    }));
  }, []);

  // Build the complete prompt
  const buildPrompt = useCallback(async () => {
    if (!state.prompt) return;

    setState(prev => ({ ...prev, isBuilding: true, error: null }));
    try {
      const { content } = await promptEngineApi.buildPrompt(state.prompt, state.variables);
      const formatted = await promptEngineApi.formatPrompt(content, state.selectedTool as any);
      setState(prev => ({ ...prev, builtPrompt: formatted, isBuilding: false }));
    } catch (error) {
      const errorMsg = error instanceof Error ? error.message : 'Unknown error';
      setState(prev => ({ ...prev, error: errorMsg, isBuilding: false }));
    }
  }, [state.prompt, state.variables, state.selectedTool]);

  // Copy prompt to clipboard
  const copyToClipboard = useCallback(async () => {
    if (state.builtPrompt) {
      await navigator.clipboard.writeText(state.builtPrompt);
    }
  }, [state.builtPrompt]);

  // Download prompt as file
  const downloadPrompt = useCallback(() => {
    if (!state.builtPrompt) return;

    const element = document.createElement('a');
    element.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(state.builtPrompt));
    element.setAttribute('download', `${state.prompt?.id || 'prompt'}.txt`);
    element.style.display = 'none';
    document.body.appendChild(element);
    element.click();
    document.body.removeChild(element);
  }, [state.builtPrompt, state.prompt?.id]);

  return {
    ...state,
    loadPrompt,
    setVariable,
    buildPrompt,
    copyToClipboard,
    downloadPrompt,
    setSelectedTool: (tool: string) => setState(prev => ({ ...prev, selectedTool: tool }))
  };
}
