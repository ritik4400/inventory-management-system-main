import axios from 'axios'

const api = axios.create({ baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5228/api' })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('inventory_token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use((response) => response, (error) => {
  if (error.response?.status === 401) {
    localStorage.removeItem('inventory_token')
    localStorage.removeItem('inventory_user')
    window.dispatchEvent(new Event('inventory:unauthorized'))
  }
  return Promise.reject(error)
})

export function getApiError(error, fallback = 'Something went wrong. Please try again.') {
  const data = error.response?.data
  if (data?.errors) return Object.values(data.errors).flat().join(' ')
  return data?.error || data?.title || fallback
}

export default api
