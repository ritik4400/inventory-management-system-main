import { Activity, CircleDollarSign, PackageCheck } from 'lucide-react'
import { useTheme } from '../../context/ThemeContext'
import BrandLogo from '../common/BrandLogo'
import heroImage from '../../assets/hero.png'

export default function AuthVisual({ signup = false }) {
  const { theme, toggleTheme } = useTheme()
  return <aside className="auth-visual">
    <div className="visual-noise" />
    <div className="visual-topline"><BrandLogo /><button className="visual-theme" onClick={toggleTheme} aria-label="Toggle color theme">{theme === 'light' ? 'Light' : 'Dark'} <span>{theme === 'light' ? '◐' : '◑'}</span></button></div>
    <div className="visual-copy"><span className="visual-kicker">{signup ? 'A clearer beginning' : 'Inventory intelligence'}</span><h1>{signup ? <>Build your<br /><em>ground truth.</em></> : <>Know what<br /><em>moves.</em></>}</h1><p>{signup ? 'A focused operating layer for the products your team depends on.' : 'Turn every product, category, and quantity into a calm operating rhythm.'}</p><div className="visual-action"><span className="pulse-dot" /> Live workspace <span className="action-line" /></div></div>
    <div className="launch-scene" aria-hidden="true"><div className="scene-grid" /><img className="visual-bottom-art" src={heroImage} alt="" /><div className="orbit orbit-one" /><div className="orbit orbit-two" /><div className="scene-core"><div className="cube cube-back" /><div className="cube cube-front"><span>+</span></div><div className="cube cube-top" /></div><div className="floating-chip chip-one"><PackageCheck size={14} /><span>Stock synced</span></div><div className="floating-chip chip-two"><CircleDollarSign size={14} /><span>Worth tracked</span></div><div className="floating-chip chip-three"><Activity size={14} /><span>Live signal</span></div></div>
    <div className="visual-footer"><span>01</span><div className="footer-rule" /><span>Clarity for every shelf</span></div>
  </aside>
}