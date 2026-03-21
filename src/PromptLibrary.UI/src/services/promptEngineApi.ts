// services/promptEngineApi.ts
// Communicates with the .NET PromptEngine backend

export interface PromptDefinition {
  id: string;
  name: string;
  version: string;
  description: string;
  tags: string[];
  parameters: PromptParameter[];
  template: string;
}

export interface PromptParameter {
  name: string;
  description: string;
  type: 'string' | 'integer' | 'boolean' | 'array';
  required: boolean;
  default?: string | number | boolean;
  options?: string[];
}

export interface PromptResult {
  success: boolean;
  content: string;
  error?: string;
  metadata: Record<string, unknown>;
  executionTimeMs: number;
  aiTool: string;
}

const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000/api';

class PromptEngineService {
  /**
   * Load a prompt definition by path
   */
  async loadPrompt(templatePath: string): Promise<PromptDefinition> {
    const response = await fetch(`${API_BASE_URL}/prompts/load`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ templatePath })
    });

    if (!response.ok) {
      throw new Error(`Failed to load prompt: ${response.statusText}`);
    }

    return response.json();
  }

  /**
   * Build a complete prompt by resolving blocks and substituting variables
   */
  async buildPrompt(
    definition: PromptDefinition,
    variables: Record<string, string>
  ): Promise<{ content: string; metadata: Record<string, unknown> }> {
    const response = await fetch(`${API_BASE_URL}/prompts/build`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ definition, variables })
    });

    if (!response.ok) {
      throw new Error(`Failed to build prompt: ${response.statusText}`);
    }

    return response.json();
  }

  /**
   * Format a prompt for a specific AI tool
   */
  async formatPrompt(
    content: string,
    aiTool: 'gpt-4' | 'claude-3' | 'copilot' | 'cursor'
  ): Promise<string> {
    const response = await fetch(`${API_BASE_URL}/prompts/format`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ content, aiTool })
    });

    if (!response.ok) {
      throw new Error(`Failed to format prompt: ${response.statusText}`);
    }

    const { formatted } = await response.json();
    return formatted;
  }

  /**
   * Search for prompts matching criteria
   */
  async searchPrompts(
    searchTerm?: string,
    tags?: string[],
    language?: string
  ): Promise<PromptDefinition[]> {
    const params = new URLSearchParams();
    if (searchTerm) params.append('search', searchTerm);
    if (tags?.length) params.append('tags', tags.join(','));
    if (language) params.append('language', language);

    const response = await fetch(`${API_BASE_URL}/prompts/search?${params.toString()}`);

    if (!response.ok) {
      throw new Error(`Failed to search prompts: ${response.statusText}`);
    }

    return response.json();
  }

  /**
   * Get list of supported AI tools
   */
  async getSupportedTools(): Promise<Array<{ name: string; label: string; contextWindow: number }>> {
    const response = await fetch(`${API_BASE_URL}/tools/supported`);

    if (!response.ok) {
      throw new Error(`Failed to get tools: ${response.statusText}`);
    }

    return response.json();
  }

  /**
   * Execute a complete workflow
   */
  async executeWorkflow(
    workflowId: string,
    inputs: Record<string, unknown>
  ): Promise<{ workflowExecutionId: string; status: 'started' | 'failed' }> {
    const response = await fetch(`${API_BASE_URL}/workflows/execute`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ workflowId, inputs })
    });

    if (!response.ok) {
      throw new Error(`Failed to execute workflow: ${response.statusText}`);
    }

    return response.json();
  }

  /**
   * Get workflow execution status
   */
  async getWorkflowStatus(executionId: string): Promise<{
    status: 'pending' | 'running' | 'completed' | 'failed';
    progress: number;
    currentStep: string;
    results?: Record<string, unknown>;
    error?: string;
  }> {
    const response = await fetch(`${API_BASE_URL}/workflows/${executionId}/status`);

    if (!response.ok) {
      throw new Error(`Failed to get workflow status: ${response.statusText}`);
    }

    return response.json();
  }
}

export default new PromptEngineService();
