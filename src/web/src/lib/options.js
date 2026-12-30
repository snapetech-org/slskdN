import api from './api';

export const getCurrent = async () => {
  return (await api.get('/options')).data;
};

export const applyOverlay = async (overlay) => {
  return (await api.patch('/options', overlay)).data;
};

export const getCurrentDebugView = async () => {
  return (await api.get('/options/debug')).data;
};

export const getYaml = async ({ withVersion = false } = {}) => {
  const response = await api.get('/options/yaml');
  return withVersion ? { yaml: response.data, version: response.headers.etag } : response.data;
};

export const getYamlLocation = async () => {
  return (await api.get('/options/yaml/location')).data;
};

export const validateYaml = async ({ yaml }) => {
  return (await api.post('/options/yaml/validate', JSON.stringify(yaml))).data;
};

export const updateYaml = async ({ yaml, version }) => {
  if (version) {
    return (await api.put('/options/yaml', JSON.stringify(yaml), { headers: { 'If-Match': version } })).data;
  }
  return (await api.put('/options/yaml', JSON.stringify(yaml))).data;
};

export const updateDhtPolicy = async ({ enabled, lanOnly, expectedEnabled, expectedLanOnly }) => {
  return (await api.put('/options/dht-policy', { enabled, lanOnly, expectedEnabled, expectedLanOnly })).data;
};

export const reviewStorage = async () => {
  return (await api.get('/options/storage-review')).data;
};
