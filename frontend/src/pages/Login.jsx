import { useState } from 'react'
import { Eye, EyeOff, MoveRight } from 'lucide-react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { getApiError } from '../services/api'
import Field from '../components/common/Field'
import AuthVisual from '../components/auth/AuthVisual'
import BrandLogo from '../components/common/BrandLogo'

export default function Login() {
  const [form, setForm] = useState({ username: '', password: '' }); const [showPassword, setShowPassword] = useState(false); const [error, setError] = useState(''); const [loading, setLoading] = useState(false)
  const { signIn } = useAuth(); const navigate = useNavigate(); const location = useLocation()
  const submit = async (event) => { event.preventDefault(); setError(''); if (!form.username.trim() || !form.password) return setError('Enter your username and password.'); setLoading(true); try { await signIn(form); navigate(location.state?.from?.pathname || '/dashboard', { replace: true }) } catch (requestError) { const emailHint = requestError.response?.status === 401 && form.username.includes('@'); setError(emailHint ? 'Use the username you created during signup, not your email address.' : getApiError(requestError, 'Unable to sign in. Check your credentials.')) } finally { setLoading(false) } }
  return <div className="auth-page premium-auth"><AuthVisual /><main className="auth-main"><div className="auth-mobile-brand"><BrandLogo /></div><div className="auth-card"><span className="auth-overline">Welcome back</span><h2>Return to your<br /><em>workspace.</em></h2><p>Sign in to keep your inventory moving.</p><form className="form-stack" onSubmit={submit}><Field label="Username"><input autoComplete="username" value={form.username} onChange={(event) => setForm({ ...form, username: event.target.value })} placeholder="e.g. adminA" /></Field><Field label="Password"><div className="input-wrap"><input autoComplete="current-password" type={showPassword ? 'text' : 'password'} value={form.password} onChange={(event) => setForm({ ...form, password: event.target.value })} placeholder="Your password" /><button type="button" className="input-action" onClick={() => setShowPassword(!showPassword)} aria-label={showPassword ? 'Hide password' : 'Show password'}>{showPassword ? <EyeOff size={17} /> : <Eye size={17} />}</button></div></Field>{error && <div className="form-error" role="alert">{error}</div>}<button className="auth-submit" disabled={loading}>{loading ? 'Signing in...' : 'Sign in'} {!loading && <MoveRight size={17} />}</button></form><div className="auth-switch">New to WeBS Inventory? <Link to="/signup">Create an account</Link></div></div><div className="auth-note">Secure workspace access <span /> Local inventory operations</div></main></div>
}
