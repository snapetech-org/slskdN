import { tokenKey, tokenPassthroughValue } from '../config';
import {
  getLocalStorageItem,
  getSessionStorageItem,
  removeLocalStorageItem,
  removeSessionStorageItem,
  setStorageItem,
  setSessionStorageItem,
} from './storage';

const endedKey = 'slskdn:session-ended';
export const sessionEnded = () => getSessionStorageItem(endedKey) === 'true';
export const acknowledgeSessionEnd = () => removeSessionStorageItem(endedKey);

export const getToken = () =>
  getSessionStorageItem(tokenKey) || getLocalStorageItem(tokenKey);
export const setToken = (storage, token) => {
  acknowledgeSessionEnd();
  return setStorageItem(storage, tokenKey, token);
};
export const clearToken = () => {
  removeLocalStorageItem(tokenKey);
  removeSessionStorageItem(tokenKey);
};

export const isPassthroughEnabled = () => getToken() === tokenPassthroughValue;

// Keep the reason across a reload in this tab only. Never persist the rejected token.
export const expireToken = () => {
  clearToken();
  setSessionStorageItem(endedKey, 'true');
};
