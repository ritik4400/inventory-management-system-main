import api from './api'
export const getProducts = (search = '') => api.get('/products', { params: search ? { search } : {} })
export const createProduct = (payload) => api.post('/products', payload)
export const updateProduct = (id, payload) => api.put(`/products/${id}`, payload)
export const deleteProduct = (id) => api.delete(`/products/${id}`)
export const getCatalogProducts = (companyId, search = '') => api.get(`/catalog/${companyId}/products`, { params: search ? { name: search } : {} })
export const getCatalogProductById = (companyId, id) => api.get(`/catalog/${companyId}/products/${id}`)
