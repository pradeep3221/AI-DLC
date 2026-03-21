// components/ParameterForm.tsx

import React from 'react';
import { PromptParameter } from '../services/promptEngineApi';

interface ParameterFormProps {
  parameters: PromptParameter[];
  values: Record<string, string>;
  onChange: (name: string, value: string) => void;
}

export default function ParameterForm({ parameters, values, onChange }: ParameterFormProps) {
  return (
    <form className="parameter-form">
      {parameters.map(param => (
        <div key={param.name} className={`form-group ${param.required ? 'required' : ''}`}>
          <label htmlFor={param.name}>
            {param.name}
            {param.required && <span className="required-asterisk">*</span>}
          </label>

          <p className="description">{param.description}</p>

          {param.type === 'string' && !param.options ? (
            <input
              id={param.name}
              type="text"
              value={values[param.name] || ''}
              onChange={e => onChange(param.name, e.target.value)}
              placeholder={param.default as string}
              required={param.required}
            />
          ) : param.type === 'string' && param.options ? (
            <select
              id={param.name}
              value={values[param.name] || ''}
              onChange={e => onChange(param.name, e.target.value)}
              required={param.required}
            >
              <option value="">-- Select an option --</option>
              {param.options.map(option => (
                <option key={option} value={option}>
                  {option}
                </option>
              ))}
            </select>
          ) : param.type === 'boolean' ? (
            <input
              id={param.name}
              type="checkbox"
              checked={values[param.name] === 'true'}
              onChange={e => onChange(param.name, e.target.checked ? 'true' : 'false')}
            />
          ) : param.type === 'integer' ? (
            <input
              id={param.name}
              type="number"
              value={values[param.name] || ''}
              onChange={e => onChange(param.name, e.target.value)}
              required={param.required}
            />
          ) : (
            <textarea
              id={param.name}
              value={values[param.name] || ''}
              onChange={e => onChange(param.name, e.target.value)}
              placeholder={param.default as string}
              rows={4}
              required={param.required}
            />
          )}
        </div>
      ))}
    </form>
  );
}
