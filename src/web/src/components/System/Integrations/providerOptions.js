// A disabled provider can still be configured. A missing option section
// means the host hasn't exposed settings for that provider.
export const providerOptions = (options = {}) => {
  const integration = options.integration ?? options.Integration ??
    options.integrations ?? options.Integrations;
  const sections = new Map(
    Object.entries(integration ?? {})
      .filter(([, value]) => value && typeof value === 'object' && !Array.isArray(value))
      .map(([key, value]) => [key.toLowerCase(), value]),
  );
  const supports = (key) => sections.has(key.toLowerCase());
  return {
    get: (key) => sections.get(key.toLowerCase()) ?? {},
    supports,
    filter: (patch) => Object.fromEntries(
      Object.entries(patch).filter(([key]) => supports(key)),
    ),
    yamlSetter: (document) => (path, value) => {
      if (supports(path[1])) document.setIn(path, value);
    },
  };
};
