import { request } from './client.js';

export const getBranches = (franchiseId) => request(`/api/franchises/${franchiseId}/branches`);

export const getBranch = (branchId) => request(`/api/branches/${branchId}`);

export const createBranch = (franchiseId, name) =>
  request(`/api/franchises/${franchiseId}/branches`, { method: 'POST', body: { name } });
