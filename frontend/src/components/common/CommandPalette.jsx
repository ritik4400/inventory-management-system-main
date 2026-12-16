import { useEffect, useState } from 'react'
import { BarChart3, FolderOpen, LogOut, Package, Plus, Search, X } from 'lucide-react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../../context/AuthContext'

export default function CommandPalette({ onClose, onCreateProduct, onCreateCategory }) {
  const [query, setQuery] = useState('')
  const navigate = useNavigate()
  const { signOut } = useAuth()
  const commands = [
    { label: 'Create product', icon: Plus, action: onCreateProduct },
    { label: 'Create category', icon: Plus, action: onCreateCategory },
    { label: 'Dashboard', icon: BarChart3, action: () => navigate('/dashboard') },
    { label: 'Products', icon: Package, action: () => navigate('/products') },
    { label: 'Categories', icon: FolderOpen, action: () => navigate('/categories') },
    { label: 'Sign out', icon: LogOut, action: signOut },
  ]
  const results = commands.filter((command) => command.label.toLowerCase().includes(query.toLowerCase()))
  useEffect(() => { const onKey = (event) => { if (event.key === 'Escape') onClose() }; window.addEventListener('keydown', onKey); return () => window.removeEventListener('keydown', onKey) }, [onClose])
  return <div className="modal-backdrop palette-backdrop" onMouseDown={(event) => event.target === event.currentTarget && onClose()}><section className="command-palette" role="dialog" aria-modal="true" aria-label="Command palette"><div className="palette-search"><Search size={17} /><input autoFocus value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Search commands..." /><button className="icon-button" onClick={onClose} aria-label="Close command palette"><X size={17} /></button></div><div className="palette-list">{results.map(({ label, icon: Icon, action }) => <button className="palette-item" key={label} onClick={() => { action(); onClose() }}><Icon size={17} /><span>{label}</span><kbd>↵</kbd></button>)}{results.length === 0 && <div className="palette-empty">No commands found</div>}</div><div className="palette-footer"><span>Navigate with search</span><kbd>Esc</kbd><span>to close</span></div></section></div>
}
