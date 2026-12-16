import { useEffect, useState } from 'react'
import { ArrowLeft, Moon, PackageCheck, ShieldCheck, Sun } from 'lucide-react'
import { Link, useParams } from 'react-router-dom'
import { getCatalogProductById } from '../services/productService'
import { getApiError } from '../services/api'
import BrandLogo from '../components/common/BrandLogo'
import { useTheme } from '../context/ThemeContext'

const formatCurrency = (value) => new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(Number(value || 0))

function getDiscountDetails(mrp, price) {
  const safeMrp = Number(mrp || 0)
  const safePrice = Number(price || 0)
  const amount = Math.max(safeMrp - safePrice, 0)
  const percentage = safeMrp > 0 ? (amount / safeMrp) * 100 : 0
  return { amount, percentage }
}

export default function ProductDetailPage() {
  const { companyId, id } = useParams()
  const { theme, toggleTheme } = useTheme()
  const [product, setProduct] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [imageError, setImageError] = useState(false)

  useEffect(() => {
    const load = async () => {
      if (!companyId || !id) return
      setLoading(true)
      setError('')
      try {
        const { data } = await getCatalogProductById(companyId, id)
        setProduct(data)
      } catch (requestError) {
        setError(getApiError(requestError, 'Unable to load this product.'))
      } finally {
        setLoading(false)
      }
    }
    load()
  }, [companyId, id])

  if (loading) return <div className="catalog-page"><main className="catalog-detail shell-loading"><div className="skeleton skeleton-large" /></main></div>
  if (error) return <div className="catalog-page"><main className="catalog-detail empty-error"><Link className="catalog-back" to={`/catalog/${companyId}`}><ArrowLeft size={16} />Back to catalog</Link><div className="catalog-empty error-panel"><strong>Product not available</strong><p>{error}</p></div></main></div>
  if (!product) return null

  const discount = getDiscountDetails(product.mrp, product.price)
  const inStock = product.quantity > 0

  return (
    <div className="catalog-page">
      <header className="catalog-header catalog-detail-header"><Link className="catalog-logo" to={`/catalog/${companyId}`} aria-label="Store home"><BrandLogo compact /></Link><span className="catalog-kicker">Official storefront</span><button className="catalog-theme-toggle" type="button" onClick={toggleTheme} aria-label="Toggle store theme" title="Toggle theme">{theme === 'light' ? <Moon size={15} /> : <Sun size={15} />}</button></header>
      <main className="catalog-detail">
        <Link className="catalog-back" to={`/catalog/${companyId}`}><ArrowLeft size={16} />Back to catalog</Link>
        <div className="product-detail-layout">
          <div className="product-detail-image-wrap">
            {product.imageUrl && !imageError ? (
              <img src={product.imageUrl} alt={product.name} onError={() => setImageError(true)} />
            ) : (
              <div className="product-detail-fallback">{product.name.slice(0, 1).toUpperCase()}</div>
            )}
          </div>
          <div className="product-detail-copy">
            <span className="eyebrow">{product.categoryName}</span>
            <h1>{product.name}</h1>
            <div className="product-price-row">
              <strong>{formatCurrency(product.price)}</strong>
              <span>{formatCurrency(product.mrp)}</span>
            </div>
            <div className="detail-save-line">
              <span className="discount-tag">{discount.percentage.toFixed(2)}% OFF</span>
              <span>You save {formatCurrency(discount.amount)}</span>
            </div>
            <div className="detail-metadata">
              <div className={`status-row ${inStock ? 'healthy' : 'out'}`}>
                <PackageCheck size={16} />
                {inStock ? 'In Stock' : 'Out of Stock'}
              </div>
              <div className="stock-count">
                <ShieldCheck size={16} />
                {product.quantity} units available
              </div>
            </div>
            <p className="detail-note">Premium inventory presentation for the current company catalog. This page is informational only.</p>
          </div>
        </div>
      </main>
    </div>
  )
}
