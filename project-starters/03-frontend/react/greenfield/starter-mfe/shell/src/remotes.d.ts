// Type declarations for Module Federation remote modules.
// Each remote exposes modules declared here so TypeScript can resolve imports.

declare module 'features_mfe/FeaturesApp' {
  import { ComponentType } from 'react';
  const FeaturesApp: ComponentType;
  export default FeaturesApp;
}
