import { useState } from 'react'
import { createPortal } from 'react-dom'
import { api } from '../utilidades/api.js'
import { useCarga, useEnvio, usePagina } from '../utilidades/hooks.js'
import { agregarDiasHabiles, fecha, hoy } from '../utilidades/formato.js'
import { Encabezado, Mensajes, Modal, Paginacion } from '../componentes/Comunes.jsx'
import FormularioSolicitud from '../componentes/FormularioSolicitud.jsx'
import Desglose from '../componentes/Desglose.jsx'
import Tareas from '../componentes/Tareas.jsx'

function claseFila(solicitud) {
  if (solicitud.estado === 'Vencida') return 'table-danger'
  if (agregarDiasHabiles(solicitud.fechaIngreso, 5) === hoy()) return 'table-warning'
  return solicitud.estado === 'Nueva' ? 'table-success' : ''
}

export default function Solicitudes({ sesion }) {
  const lista = usePagina('/api/solicitudes', 5)
  const catalogos = useCarga(async signal => {
    const [representantes, estados] = await Promise.all([
      api('/api/representantes', { signal }),
      api('/api/estados', { signal })
    ])
    return { representantes, estados }
  }, [])
  const [ventana, setVentana] = useState(null)
  const [mensaje, setMensaje] = useState('')
  const [error, setError] = useState('')
  const { enviando, enviar } = useEnvio()

  const [cerrar] = useState(() => () => setVentana(null))
  const abrir = nueva => { setMensaje(''); setError(''); setVentana(nueva) }

  const guardada = texto => {
    setVentana(null)
    setMensaje(texto)
    lista.volverAlInicio()
  }

  // El listado no trae todos los campos, por eso se consulta el detalle antes de editar.
  const editar = async id => {
    abrir(null)
    try {
      abrir({ tipo: 'editar', solicitud: await api(`/api/solicitudes/${id}`) })
    } catch (fallo) {
      setError(fallo.message)
    }
  }

  const eliminar = () => enviar(async () => {
    try {
      await api(`/api/solicitudes/${ventana.solicitud.idSolicitud}`, { metodo: 'DELETE' })
      guardada('La solicitud se elimino correctamente.')
    } catch (fallo) {
      setVentana(null)
      setError(fallo.message)
    }
  })

  return (
    <>
      <div className="container py-4 app-page solicitudes-page">
        <div className="page-header">
          <h1>Solicitudes</h1>
          <div className="page-header-actions">
            <button type="button" className="btn btn-primary" disabled={!catalogos.datos}
              onClick={() => abrir({ tipo: 'crear' })}>Nueva solicitud</button>
          </div>
        </div>
        <Mensajes mensaje={mensaje} error={error || lista.error || catalogos.error} />

        <div className="table-responsive">
          <table className="table table-hover align-middle">
            <thead>
              <tr><th>Consecutivo</th><th>Título</th><th>Representante</th><th>Estado</th><th>Fecha de ingreso</th><th>Acciones</th></tr>
            </thead>
            <tbody>
              {lista.filas.map(solicitud => (
                <tr key={solicitud.idSolicitud} className={claseFila(solicitud)}>
                  <td>{solicitud.consecutivoOficio}</td>
                  <td>{solicitud.titulo}</td>
                  <td>{solicitud.representante}</td>
                  <td>{solicitud.estado}</td>
                  <td>{fecha(solicitud.fechaIngreso)}</td>
                  <td className="text-nowrap">
                    <button type="button" className="btn btn-sm btn-primary" onClick={() => abrir({ tipo: 'desglose', solicitud })}>Desglose</button>{' '}
                    <button type="button" className="btn btn-sm btn-info" onClick={() => abrir({ tipo: 'tareas', solicitud })}>Tareas</button>{' '}
                    <button type="button" className="btn btn-sm btn-edit" disabled={!catalogos.datos} onClick={() => editar(solicitud.idSolicitud)}>Editar</button>{' '}
                    <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => abrir({ tipo: 'eliminar', solicitud })}>Eliminar</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
        <Paginacion pagina={lista.pagina} total={lista.totalPaginas} etiqueta="Paginacion de solicitudes"
          onCambiar={n => { setMensaje(''); setError(''); lista.setPagina(n) }} />

        {ventana?.tipo === 'editar' && (
          <FormularioSolicitud solicitud={ventana.solicitud} {...catalogos.datos} onCerrar={cerrar}
            onGuardada={() => guardada('La solicitud se actualizo correctamente.')} />
        )}

        {ventana?.tipo === 'eliminar' && (
          <Modal titulo="Eliminar solicitud" onCerrar={cerrar}>
            <Encabezado titulo="Eliminar solicitud" onCerrar={cerrar} />
            <div className="modal-body">¿Desea eliminar la solicitud <strong>{ventana.solicitud.consecutivoOficio}</strong>?</div>
            <div className="modal-footer">
              <button type="button" className="btn btn-outline-secondary" onClick={cerrar}>Cancelar</button>
              <button type="button" className="btn btn-danger" disabled={enviando} onClick={eliminar}>Eliminar</button>
            </div>
          </Modal>
        )}
      </div>

      {ventana?.tipo === 'crear' && (
        <FormularioSolicitud {...catalogos.datos} onCerrar={cerrar}
          onGuardada={() => guardada('La solicitud se creo correctamente.')} />
      )}

      {(ventana?.tipo === 'desglose' || ventana?.tipo === 'tareas') && createPortal(
        // Fuera de .content: el original mostraba esta ventana en un iframe, sin esos estilos.
        <Modal titulo={ventana.tipo === 'desglose' ? 'Desglose' : 'Tareas'} onCerrar={cerrar}
          className="gestion-modal" dialogo="modal-fullscreen-xl-down modal-dialog-scrollable">
          <Encabezado titulo={ventana.tipo === 'desglose' ? 'Desglose' : 'Tareas'} onCerrar={cerrar} />
          <div className="modal-body p-0">
            <div className="gestion-contenido modal-page">
              {ventana.tipo === 'desglose'
                ? <Desglose idSolicitud={ventana.solicitud.idSolicitud} />
                : <Tareas idSolicitud={ventana.solicitud.idSolicitud} nombreUsuario={sesion.usuario.nombreCompleto} />}
            </div>
          </div>
        </Modal>,
        document.body
      )}
    </>
  )
}
