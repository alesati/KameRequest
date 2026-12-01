// Pantalla comun de los catalogos: listado, alta, edicion y eliminacion.
import { useState } from 'react'
import { api } from '../utilidades/api.js'
import { useEnvio, usePagina } from '../utilidades/hooks.js'
import { Enlace } from '../utilidades/rutas.jsx'
import { Encabezado, Mensajes, Modal, Paginacion } from './Comunes.jsx'

export default function Mantenimiento({
  titulo, textoNuevo, url, urlLista = url, tamano, etiquetaPaginas, columnas, celdas, id,
  edicionDeshabilitada, tituloEliminar, preguntaEliminar, mensajeEliminado, Formulario
}) {
  const lista = usePagina(urlLista, tamano)
  const [ventana, setVentana] = useState(null)
  const [aviso, setAviso] = useState({ mensaje: '', error: '' })
  const { enviando, enviar } = useEnvio()
  const [cerrar] = useState(() => () => setVentana(null))

  const abrir = nueva => { setAviso({ mensaje: '', error: '' }); setVentana(nueva) }

  const terminar = (mensaje, error = '') => {
    setVentana(null)
    setAviso({ mensaje, error })
    lista.volverAlInicio()
  }

  const eliminar = () => enviar(async () => {
    try {
      await api(`${url}/${ventana.fila[id]}`, { metodo: 'DELETE' })
      terminar(mensajeEliminado)
    } catch (fallo) {
      terminar('', fallo.message)
    }
  })

  return (
    <>
      <div className="container py-4 app-page maintenance-page">
        <div className="page-header">
          <h1>{titulo}</h1>
          <div className="page-header-actions">
            <Enlace a="/Mantenimientos" className="btn btn-outline-secondary">Regresar</Enlace>
            <button type="button" className="btn btn-primary" onClick={() => abrir({ tipo: 'crear' })}>{textoNuevo}</button>
          </div>
        </div>

        <Mensajes mensaje={aviso.mensaje} error={aviso.error || lista.error} />

        <div className="table-responsive">
          <table className="table table-hover align-middle">
            <thead><tr>{columnas.map(c => <th key={c}>{c}</th>)}<th>Acciones</th></tr></thead>
            <tbody>
              {lista.filas.map(fila => (
                <tr key={fila[id]}>
                  {celdas(fila, terminar)}
                  <td className="text-nowrap">
                    <button type="button" className="btn btn-sm btn-edit" disabled={edicionDeshabilitada?.(fila)}
                      onClick={() => abrir({ tipo: 'editar', fila })}>Editar</button>{' '}
                    <button type="button" className="btn btn-sm btn-outline-danger" onClick={() => abrir({ tipo: 'eliminar', fila })}>Eliminar</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        <Paginacion pagina={lista.pagina} total={lista.totalPaginas} etiqueta={etiquetaPaginas}
          onCambiar={n => { setAviso({ mensaje: '', error: '' }); lista.setPagina(n) }} />
      </div>

      {(ventana?.tipo === 'crear' || ventana?.tipo === 'editar') && (
        <Formulario fila={ventana.fila} onCerrar={cerrar} onGuardado={terminar} />
      )}

      {ventana?.tipo === 'eliminar' && (
        <Modal titulo={tituloEliminar} onCerrar={cerrar}>
          <Encabezado titulo={tituloEliminar} onCerrar={cerrar} />
          <div className="modal-body">{preguntaEliminar(ventana.fila)}</div>
          <div className="modal-footer">
            <button type="button" className="btn btn-outline-secondary" onClick={cerrar}>Cancelar</button>
            <button type="button" className="btn btn-danger" disabled={enviando} onClick={eliminar}>Eliminar</button>
          </div>
        </Modal>
      )}
    </>
  )
}
