import { request } from './client.js';

export const getFranchises = () => request('/api/franchises');

export const getFranchise = (franchiseId) => request(`/api/franchises/${franchiseId}`);

export const createFranchise = (name) =>
  request('/api/franchises', { method: 'POST', body: { name } });

export const getTopStockProducts = (franchiseId) =>
  request(`/api/franchises/${franchiseId}/top-stock-products`);
