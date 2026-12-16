import { useCallback, useEffect, useMemo, useState } from 'react'
import { Moon, PackageSearch, Search, SlidersHorizontal, Sun, X } from 'lucide-react'
import { Link, useParams } from 'react-router-dom'
import { getCatalogProducts } from '../services/productService'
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

export default function CatalogPage() {
  const { companyId } = useParams()
  const { theme, toggleTheme } = useTheme()
  const [products, setProducts] = useState([])
  const [category, setCategory] = useState('all')
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [companyName, setCompanyName] = useState('Inventory Store')

  const load = useCallback(async (term = '') => {
    if (!companyId) return
    setLoading(true)
    setError('')
    try {
      const { data } = await getCatalogProducts(companyId, term)
      setProducts(data)
      if (data.length > 0 && !data[0].companyName) setCompanyName('Inventory Store')
      else if (data.length > 0) setCompanyName(data[0].companyName || 'Inventory Store')
    } catch (requestError) {
      setError(getApiError(requestError, 'Unable to load this catalog.'))
    } finally {
      setLoading(false)
    }
  }, [companyId])

  useEffect(() => {
    const timer = setTimeout(() => {
      load(search)
    }, 250)
    return () => clearTimeout(timer)
  }, [companyId, search, load])

  const categories = useMemo(() => {
    const names = new Set(products.map((product) => product.categoryName).filter(Boolean))
    return Array.from(names)
  }, [products])

  const filteredProducts = useMemo(() => {
    return products.filter((product) => {
      const matchesCategory = category === 'all' || product.categoryName === category
      const matchesSearch = !search || product.name.toLowerCase().includes(search.trim().toLowerCase())
      return matchesCategory && matchesSearch
    })
  }, [products, category, search])

  return (
    <div className="catalog-page">
      <header className="catalog-header">
        <div className="catalog-branding">
          <Link className="catalog-logo" to={`/catalog/${companyId}`} aria-label="Store home"><BrandLogo compact /></Link>
          <div>
            <span className="catalog-kicker">Official storefront</span>
            <h1>{companyName}</h1>
          </div>
        </div>
        <div className="catalog-toolbar">
          <label className="catalog-search">
            <Search size={16} />
            <input
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="Search products"
              aria-label="Search catalog products"
            />
            {search && (
              <button type="button" className="clear-search" onClick={() => setSearch('')} aria-label="Clear catalog search">
                <X size={15} />
              </button>
            )}
          </label>
          <label className="catalog-select">
            <SlidersHorizontal size={14} />
            <select value={category} onChange={(event) => setCategory(event.target.value)} aria-label="Filter catalog by category">
              <option value="all">All categories</option>
              {categories.map((name) => (
                <option key={name} value={name}>{name}</option>
              ))}
            </select>
          </label>
          <button className="catalog-theme-toggle" type="button" onClick={toggleTheme} aria-label="Toggle store theme" title="Toggle theme">
            {theme === 'light' ? <Moon size={15} /> : <Sun size={15} />}
          </button>
        </div>
      </header>

      <main className="catalog-main">
        {loading ? (
          <div className="catalog-grid">
            {[1, 2, 3, 4].map((item) => (
              <div className="catalog-card skeleton-card" key={item} />
            ))}
          </div>
        ) : error ? (
          <div className="catalog-empty error-panel">
            <PackageSearch size={32} />
            <strong>Catalog unavailable</strong>
            <p>{error}</p>
            <button type="button" className="primary-button" onClick={() => load()}>
              Try again
            </button>
          </div>
        ) : filteredProducts.length === 0 ? (
          <div className="catalog-empty">
            <PackageSearch size={32} />
            <strong>No products match this catalog</strong>
            <p>Search for another product or select a different category.</p>
          </div>
        ) : (
          <div className="catalog-grid">
            {filteredProducts.map((product) => {
              const discount = getDiscountDetails(product.mrp, product.price)
              const isInStock = product.quantity > 0
              return (
                <Link className="catalog-card" to={`/catalog/${companyId}/product/${product.id}`} key={product.id}>
                  <div className="catalog-image-wrap">
                    {product.imageUrl ? (
                      <img src={product.imageUrl} alt={product.name} onError={(event) => {
                        event.currentTarget.style.display = 'none'
                        event.currentTarget.parentElement?.classList.add('image-fallback')
                      }} />
                    ) : null}
                    {!product.imageUrl && <span className="product-fallback">{product.name.slice(0, 1).toUpperCase()}</span>}
                    <span className={`stock-pill ${isInStock ? 'in' : 'out'}`}>{isInStock ? 'In stock' : 'Out of stock'}</span>
                  </div>
                  <div className="catalog-card-body">
                    <div className="catalog-name-row">
                      <h3>{product.name}</h3>
                    </div>
                    <p className="catalog-category">{product.categoryName}</p>
                    <div className="catalog-price-block">
                      <strong>{formatCurrency(product.price)}</strong>
                      <span>{formatCurrency(product.mrp)}</span>
                    </div>
                    <div className="catalog-discount">
                      {discount.percentage.toFixed(2)}% OFF
                    </div>
                    <div className="catalog-meta">
                      <span>● {isInStock ? 'In stock' : 'Out of stock'}</span>
                      <span>{product.quantity} units</span>
                    </div>
                  </div>
                </Link>
              )
            })}
          </div>
        )}
      </main>
    </div>
  )
}
