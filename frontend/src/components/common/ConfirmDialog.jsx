import Modal from './Modal'
export default function ConfirmDialog({ title, children, onClose, onConfirm, loading }) {
  return <Modal title={title} onClose={onClose}><div className="modal-body"><p className="confirm-copy">{children}</p><div className="modal-actions"><button className="ghost-button" onClick={onClose}>Cancel</button><button className="danger-button" disabled={loading} onClick={onConfirm}>{loading ? 'Deleting...' : 'Delete'}</button></div></div></Modal>
}