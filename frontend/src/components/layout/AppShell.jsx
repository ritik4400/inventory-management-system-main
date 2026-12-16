import { useEffect, useRef, useState } from 'react'
import { CheckCircle2, Command, Eye, LayoutDashboard, LogOut, Menu, Moon, Package, Sun, Tags, X } from 'lucide-react'
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../../context/AuthContext'
import { useTheme } from '../../context/ThemeContext'
import CommandPalette from '../common/CommandPalette'
import BrandLogo from '../common/BrandLogo'

const navItems = [{ to: '/dashboard', label: 'Dashboard', icon: LayoutDashboard }, { to: '/products', label: 'Products', icon: Package }, { to: '/categories', label: 'Categories', icon: Tags }]

export default function AppShell() {
  const [open, setOpen] = useState(false); const [paletteOpen, setPaletteOpen] = useState(false); const [profileOpen, setProfileOpen] = useState(false)
  const { user, signOut } = useAuth(); const { theme, toggleTheme } = useTheme(); const location = useLocation(); const navigate = useNavigate(); const profileRef = useRef(null)
  const title = location.pathname === '/products' ? 'Products' : location.pathname === '/categories' ? 'Categories' : 'Overview'; const initials = (user?.username || 'U').slice(0, 2).toUpperCase()
  const logout = () => { signOut(); navigate('/login', { replace: true }) }
  useEffect(() => { const onKey = (event) => { if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') { event.preventDefault(); setPaletteOpen(true) } if (event.key === 'Escape') { setPaletteOpen(false); setProfileOpen(false) } }; window.addEventListener('keydown', onKey); return () => window.removeEventListener('keydown', onKey) }, [])
  useEffect(() => { const onPointer = (event) => { if (profileRef.current && !profileRef.current.contains(event.target)) setProfileOpen(false) }; document.addEventListener('pointerdown', onPointer); return () => document.removeEventListener('pointerdown', onPointer) }, [])
  return <div className="shell">
    <aside className={`sidebar ${open ? 'open' : ''}`}>
      <div className="sidebar-brand"><BrandLogo /></div><div className="nav-label">Workspace</div>
      <nav className="nav-list">{navItems.map(({ to, label, icon: Icon }) => <NavLink onClick={() => setOpen(false)} className="nav-item" to={to} key={to}><Icon size={17} />{label}</NavLink>)}</nav>
      <div className="sidebar-bottom"><div className="user-mini"><span className="avatar">{initials}</span><div><strong>{user?.username || 'Account'}</strong><span>Administrator</span></div></div>{user?.companyId ? <Link className="catalog-link-button" to={`/catalog/${user.companyId}`}><Eye size={15} />View store</Link> : null}<button className="logout-button" onClick={logout}><LogOut size={16} />Sign out</button></div>
    </aside>
    {open && <button className="sidebar-backdrop" type="button" onClick={() => setOpen(false)} aria-label="Close navigation" />}
    <main className="main-area">
      <header className="topbar"><div className="topbar-title"><button className="mobile-menu" onClick={() => setOpen(!open)} aria-label={open ? 'Close navigation' : 'Open navigation'}>{open ? <X size={21} /> : <Menu size={21} />}</button><div><h1>{title}</h1><small>Inventory workspace</small></div></div><div className="topbar-tools"><button className="command-trigger" onClick={() => setPaletteOpen(true)}><Command size={15} />Search commands <kbd>⌘K</kbd></button><button className="theme-toggle" onClick={toggleTheme} aria-label="Toggle color theme">{theme === 'light' ? <Moon size={17} /> : <Sun size={17} />}</button><div className="profile-wrap" ref={profileRef}><button className={`topbar-user profile-trigger ${profileOpen ? 'active' : ''}`} onClick={() => setProfileOpen((value) => !value)} aria-expanded={profileOpen} aria-haspopup="menu"><span className="avatar">{initials}</span><span className="profile-name">{user?.username}</span><span className="profile-caret">⌄</span></button>{profileOpen && <div className="profile-menu" role="menu"><div className="profile-menu-head"><span className="avatar large">{initials}</span><div><strong>{user?.username}</strong><span>Administrator</span></div></div><div className="profile-status"><CheckCircle2 size={15} /><span>Workspace active</span></div><button className="profile-menu-item" onClick={() => { toggleTheme(); setProfileOpen(false) }}><span>{theme === 'light' ? <Moon size={16} /> : <Sun size={16} />}Appearance</span><small>{theme === 'light' ? 'Light' : 'Dark'}</small></button><button className="profile-menu-item profile-signout" onClick={logout}><span><LogOut size={16} />Sign out</span></button></div>}</div></div></header>
      <Outlet />
    </main>
    {paletteOpen && <CommandPalette onClose={() => setPaletteOpen(false)} onCreateProduct={() => navigate('/products')} onCreateCategory={() => navigate('/categories')} />}
  </div>
}
