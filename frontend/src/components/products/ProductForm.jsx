import { useEffect, useMemo, useState } from 'react'
import Modal from '../common/Modal'
import Field from '../common/Field'

function formatCurrency(value) {
  return new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR', maximumFractionDigits: 0 }).format(Number(value || 0))
}

function getDiscountBreakdown(mrp, price) {
  const safeMrp = Number(mrp || 0)
  const safePrice = Number(price || 0)
  const amount = Math.max(safeMrp - safePrice, 0)
  const percentage = safeMrp > 0 ? (amount / safeMrp) * 100 : 0
  return { amount, percentage }
}

export default function ProductForm({ product, categories, onClose, onSave, loading }) {
  const [form, setForm] = useState({ name: '', quantity: '', mrp: '', price: '', categoryId: '', imageUrl: '' }); const [error, setError] = useState('')
  useEffect(() => { if (product) setForm({ name: product.name, quantity: product.quantity, mrp: product.mrp, price: product.price, categoryId: product.categoryId, imageUrl: product.imageUrl || '' }) }, [product])
  const preview = useMemo(() => getDiscountBreakdown(form.mrp, form.price), [form.mrp, form.price])
  const submit = (event) => { event.preventDefault(); setError(''); if (!form.name.trim()) return setError('Product name is required.'); if (!form.categoryId) return setError('Category is required.'); if (form.quantity === '' || Number(form.quantity) < 0) return setError('Quantity must be zero or more.'); if (form.mrp === '' || Number(form.mrp) <= 0) return setError('MRP must be greater than zero.'); if (form.price === '' || Number(form.price) <= 0) return setError('Selling price must be greater than zero.'); if (Number(form.price) > Number(form.mrp)) return setError('Selling price cannot exceed MRP.'); onSave({ name: form.name.trim(), quantity: Number(form.quantity), mrp: Number(form.mrp), price: Number(form.price), categoryId: Number(form.categoryId), imageUrl: form.imageUrl?.trim() || null }) }
  return <Modal title={product ? 'Edit product' : 'Add product'} description="Keep the catalog details precise." onClose={onClose}><form className="modal-body form-stack" onSubmit={submit}><Field label="Product name"><input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} placeholder="e.g. MacBook Air" /></Field><Field label="Category"><select value={form.categoryId} onChange={(e) => setForm({ ...form, categoryId: e.target.value })}><option value="">Select a category</option>{categories.map((category) => <option value={category.id} key={category.id}>{category.name}</option>)}</select></Field><div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 14 }}><Field label="Quantity"><input type="number" min="0" value={form.quantity} onChange={(e) => setForm({ ...form, quantity: e.target.value })} /></Field><Field label="MRP"><input type="number" min="0.01" step="0.01" value={form.mrp} onChange={(e) => setForm({ ...form, mrp: e.target.value })} /></Field></div><div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 14 }}><Field label="Selling price"><input type="number" min="0.01" step="0.01" value={form.price} onChange={(e) => setForm({ ...form, price: e.target.value })} /></Field><Field label="Image URL"><input value={form.imageUrl} onChange={(e) => setForm({ ...form, imageUrl: e.target.value })} placeholder="https://..." /></Field></div>{form.imageUrl && <div className="product-image-preview"><img src={form.imageUrl} alt="Product preview" onError={(event) => { event.currentTarget.style.display = 'none'; event.currentTarget.parentElement?.classList.add('image-fallback-box') }} /><span>Image preview</span></div>}{Number(form.mrp) > 0 && Number(form.price) > 0 && <div className="price-preview"><div><span>MRP</span><strong>{formatCurrency(form.mrp)}</strong></div><div><span>Selling Price</span><strong>{formatCurrency(form.price)}</strong></div><div><span>Discount</span><strong>{preview.percentage.toFixed(2)}% OFF</strong></div><div><span>You save</span><strong>{formatCurrency(preview.amount)}</strong></div></div>} {error && <div className="form-error">{error}</div>}<div className="modal-actions"><button type="button" className="ghost-button" onClick={onClose}>Cancel</button><button className="primary-button" disabled={loading}>{loading ? 'Saving...' : product ? 'Save changes' : 'Create product'}</button></div></form></Modal>
}