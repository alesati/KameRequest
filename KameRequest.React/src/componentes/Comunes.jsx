import { useEffect, useState } from 'react'

export function Modal({ titulo, onCerrar, className = '', dialogo = '', children }) {
  useEffect(() => {
    const tecla = e => { if (e.key === 'Escape') onCerrar() }
    document.addEventListener('keydown', tecla)
    document.body.classList.add('modal-abierto')
    return () => {
      document.removeEventListener('keydown', tecla)
      document.body.classList.remove('modal-abierto')
    }
  }, [onCerrar])

  return (
    <>
      <div
        className={`modal fade show ${className}`}
        role="dialog"
        aria-modal="true"
        aria-label={titulo}
        onMouseDown={e => { if (e.target === e.currentTarget) onCerrar() }}
      >
        <div className={`modal-dialog ${dialogo}`}>
          <div className="modal-content">{children}</div>
        </div>
      </div>
      <div className="modal-backdrop fade show" />
    </>
  )
}

export function Encabezado({ titulo, onCerrar }) {
  return (
    <div className="modal-header">
      <h2 className="modal-title fs-5">{titulo}</h2>
      <button type="button" className="btn-close" onClick={onCerrar} aria-label="Cerrar" />
    </div>
  )
}

export function Pie({ onCerrar, texto, enviando, clase = 'btn-primary' }) {
  return (
    <div className="modal-footer">
      <button type="button" className="btn btn-outline-secondary" onClick={onCerrar}>Cancelar</button>
      <button type="submit" className={`btn ${clase}`} disabled={enviando}>{texto}</button>
    </div>
  )
}

export function Mensajes({ mensaje, error }) {
  const texto = error || mensaje
  const [visible, setVisible] = useState(Boolean(texto))

  useEffect(() => {
    setVisible(Boolean(texto))
  }, [texto])

  if (!visible || !texto) return null

  const titulo = error ? 'No fue posible completar la acción' : 'Operación realizada'
  const cerrar = () => setVisible(false)

  return (
    <Modal titulo={titulo} onCerrar={cerrar} dialogo="modal-dialog-centered">
      <Encabezado titulo={titulo} onCerrar={cerrar} />
      <div className="modal-body"><p className="mb-0">{texto}</p></div>
      <div className="modal-footer">
        <button type="button" className="btn btn-primary" onClick={cerrar}>Entendido</button>
      </div>
    </Modal>
  )
}

export function Paginacion({ pagina, total, onCambiar, etiqueta, className = '' }) {
  if (total <= 1) return null
  return (
    <nav aria-label={etiqueta}>
      <ul className={`pagination ${className}`}>
        {Array.from({ length: total }, (_, i) => i + 1).map(n => (
          <li key={n} className={`page-item ${n === pagina ? 'active' : ''}`}>
            <button type="button" className="page-link" onClick={() => onCambiar(n)}>{n}</button>
          </li>
        ))}
      </ul>
    </nav>
  )
}
