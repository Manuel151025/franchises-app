import { request } from './client.js';

export const getProducts = (branchId) => request(`/api/branches/${branchId}/products`);

export const createProduct = (branchId, { name, stock }) =>
  request(`/api/branches/${branchId}/products`, { method: 'POST', body: { name, stock } });

export const updateProductStock = (productId, stock) =>
  request(`/api/products/${productId}/stock`, { method: 'PATCH', body: { stock } });
