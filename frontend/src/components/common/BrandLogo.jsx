import logoImage from '../../assets/image.png'

export default function BrandLogo({ compact = false }) {
  return <div className={`brand-logo ${compact ? 'brand-logo-compact' : ''}`} aria-label="WeBS by Prapti Inventory">
    <span className="brand-image-frame"><img src={logoImage} alt="WeBS by Prapti Inventory" /></span>
  </div>
}