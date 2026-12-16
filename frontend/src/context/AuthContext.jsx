import { createContext, useContext, useEffect, useState } from 'react'
import { login as loginRequest } from '../services/authService'

const AuthContext = createContext(null)

function decodeTokenPayload(token) {
  if (!token) return null
  try {
    const payload = token.split('.')[1]
    if (!payload) return null
    return JSON.parse(atob(payload.replace(/-/g, '+').replace(/_/g, '/')))
  } catch {
    return null
  }
}

function readUser() {
  try {
    const stored = JSON.parse(localStorage.getItem('inventory_user') || 'null')
    if (!stored) return null
    if (!stored.companyId) {
      const payload = decodeTokenPayload(localStorage.getItem('inventory_token'))
      if (payload?.CompanyId) stored.companyId = Number(payload.CompanyId)
    }
    return stored
  } catch {
    return null
  }
}

export function AuthProvider({ children }) {
  const [token, setToken] = useState(() => localStorage.getItem('inventory_token'))
  const [user, setUser] = useState(readUser)

  useEffect(() => {
    const clearSession = () => {
      localStorage.removeItem('inventory_token')
      localStorage.removeItem('inventory_user')
      localStorage.removeItem('inventory_company_name')
      setToken(null)
      setUser(null)
    }
    window.addEventListener('inventory:unauthorized', clearSession)
    return () => window.removeEventListener('inventory:unauthorized', clearSession)
  }, [])

  const signIn = async (credentials) => {
    const { data } = await loginRequest(credentials)
    const payload = decodeTokenPayload(data.token)
    const companyId = payload?.CompanyId ? Number(payload.CompanyId) : null
    const companyName = localStorage.getItem('inventory_company_name') || (companyId ? `Company ${companyId}` : 'Company Workspace')
    const nextUser = { username: credentials.username, companyId, companyName }
    localStorage.setItem('inventory_token', data.token)
    localStorage.setItem('inventory_user', JSON.stringify(nextUser))
    localStorage.setItem('inventory_company_name', companyName)
    setToken(data.token)
    setUser(nextUser)
  }

  const signOut = () => {
    localStorage.removeItem('inventory_token')
    localStorage.removeItem('inventory_user')
    localStorage.removeItem('inventory_company_name')
    setToken(null)
    setUser(null)
  }

  return <AuthContext.Provider value={{ token, user, signIn, signOut }}>{children}</AuthContext.Provider>
}

export const useAuth = () => useContext(AuthContext)
