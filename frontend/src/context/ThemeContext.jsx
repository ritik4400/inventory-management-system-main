import { createContext, useContext, useEffect, useState } from 'react'

const ThemeContext = createContext(null)

export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState(() => localStorage.getItem('webbs_theme') || localStorage.getItem('stockroom_theme') || 'light')
  useEffect(() => { document.documentElement.dataset.theme = theme; localStorage.setItem('webbs_theme', theme) }, [theme])
  return <ThemeContext.Provider value={{ theme, toggleTheme: () => setTheme((value) => value === 'light' ? 'dark' : 'light') }}>{children}</ThemeContext.Provider>
}

export const useTheme = () => useContext(ThemeContext)
