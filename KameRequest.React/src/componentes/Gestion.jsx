// Estructura compartida por las ventanas de tareas y desgloses.
import { useEffect, useRef, useState } from 'react'
import { api } from '../utilidades/api.js'
import { useCarga, useEnvio, usePagina } from '../utilidades/hooks.js'
import { fecha } from '../utilidades/formato.js'
import { Paginacion } from './Comunes.jsx'

export function useGestion(idSolicitud, recurso) {
  const url = `/api/solicitudes/${idSolicitud}/${recurso}`
  const solicitud = useCarga(signal => api(`/api/solicitudes/${idSolicitud}`, { signal }), [idSolicitud])
  const lista = usePagina(url, 5)
  const [formulario, setFormulario] = useState(null)
  const envio = useEnvio()

  const abrir = nuevo => { envio.setError(''); setFormulario(nuevo) }
  const cerrar = () => abrir(null)

  const ejecutar = (ruta, metodo, cuerpo) => envio.enviar(async () => {
    await api(url + ruta, { metodo, cuerpo })
    setFormulario(null)
    lista.volverAlInicio()
  })

  return { solicitud: solicitud.datos, errorSolicitud: solicitud.error, lista, formulario, abrir, cerrar, ejecutar, ...envio }
}

export function Contenedor({ gestion, tituloTabla, textoNuevo, etiquetaPaginas, encabezados, vacio, filas, children }) {
  const { solicitud, lista, error, errorSolicitud, setError, abrir } = gestion
  const aviso = error || errorSolicitud || lista.error

  return (
    <div className="container-fluid mt-4 px-4 solicitudes-page gestion-listado">
      {aviso && (
        <div className="alert alert-warning alert-dismissible fade show" role="alert">
          {aviso}
          <button type="button" className="btn-close" onClick={() => setError('')} aria-label="Cerrar" />
        </div>
      )}

      {solicitud && (
        <div className="card bg-light mb-4 shadow-sm">
          <div className="card-body">
            <small className="text-muted fw-bold">Oficio: {solicitud.consecutivoOficio}</small>
            <h3 className="card-title text-primary mt-1">{solicitud.titulo}</h3>
            <p className="card-text">{solicitud.descripcion}</p>
            <hr />
            <div className="row text-center text-md-start">
              <div className="col-md-3"><strong>Representante:</strong> {solicitud.representante}</div>
              <div className="col-md-3"><strong>Fecha Ingreso:</strong> {fecha(solicitud.fechaIngreso)}</div>
              <div className="col-md-3"><strong>Fecha Respuesta:</strong> {fecha(solicitud.fechaRespuesta) || 'N/A'}</div>
              <div className="col-md-3"><strong>Fecha Inicio:</strong> {fecha(solicitud.fechaInicio) || 'N/A'}</div>
            </div>
          </div>
        </div>
      )}

      <div className="card shadow-sm gestion-tabla">
        <div className="card-header bg-dark text-white d-flex justify-content-between align-items-center">
          <h5 className="mb-0">{tituloTabla}</h5>
          <button type="button" className="btn btn-success btn-sm" onClick={() => abrir({ tipo: 'nuevo' })}>{textoNuevo}</button>
        </div>
        <div className="card-body">
          <div className="table-responsive">
            <table className="table table-bordered table-striped align-middle text-center">
              <thead className="table-secondary"><tr>{encabezados}</tr></thead>
              <tbody>
                {lista.filas.length > 0 ? filas : (
                  <tr><td colSpan={encabezados.length} className="text-center py-3 text-muted">{lista.cargando ? 'Cargando...' : vacio}</td></tr>
                )}
              </tbody>
            </table>
          </div>
          <Paginacion pagina={lista.pagina} total={lista.totalPaginas} onCambiar={lista.setPagina}
            etiqueta={etiquetaPaginas} className="justify-content-center mb-0" />
        </div>
      </div>

      {children}
    </div>
  )
}

export function Panel({ titulo, color = '', onCerrar, children }) {
  const nodo = useRef(null)
  // Al abrirse, el formulario queda a la vista (solo una vez).
  useEffect(() => { nodo.current?.scrollIntoView({ block: 'nearest', behavior: 'smooth' }) }, [])

  return (
    <div className="gestion-formulario" ref={nodo}>
      <div className="gestion-formulario-dialog">
        <div className="gestion-formulario-content">
          <div className={`gestion-formulario-header ${color}`}>
            <h5 className="modal-title">{titulo}</h5>
            <button type="button" className={`btn-close ${color ? 'btn-close-white' : ''}`} onClick={onCerrar} aria-label="Cerrar" />
          </div>
          {children}
        </div>
      </div>
    </div>
  )
}

export function PanelEliminar({ titulo, gestion, onConfirmar }) {
  return (
    <Panel titulo={titulo} onCerrar={gestion.cerrar}>
      <div className="gestion-formulario-body">¿Realmente desea eliminar el elemento seleccionado?</div>
      <div className="gestion-formulario-footer">
        <button type="button" className="btn btn-secondary" onClick={gestion.cerrar}>Cancelar</button>
        <button type="button" className="btn btn-danger" disabled={gestion.enviando} onClick={onConfirmar}>Eliminar</button>
      </div>
    </Panel>
  )
}

export function Acciones({ onEditar, onEliminar }) {
  return (
    <div className="d-flex justify-content-center gap-1">
      <button type="button" className="btn btn-sm btn-edit" onClick={onEditar}>Editar</button>
      <button type="button" className="btn btn-sm btn-outline-danger" onClick={onEliminar}>Eliminar</button>
    </div>
  )
}
