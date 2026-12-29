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

export const getYaml = async () => {
  return (await api.get('/options/yaml')).data;
};

export const getYamlLocation = async () => {
  return (await api.get('/options/yaml/location')).data;
};

export const validateYaml = async ({ yaml }) => {
  return (await api.post('/options/yaml/validate', JSON.stringify(yaml))).data;
};

export const updateYaml = async ({ yaml }) => {
  return (await api.put('/options/yaml', JSON.stringify(yaml))).data;
};

export const updateDhtPolicy = async ({ enabled, lanOnly }) => {
  return (await api.put('/options/dht-policy', { enabled, lanOnly })).data;
};
