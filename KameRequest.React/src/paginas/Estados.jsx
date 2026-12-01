import { api } from '../utilidades/api.js'
import { useEnvio, useFormulario } from '../utilidades/hooks.js'
import { Encabezado, Modal, Pie } from '../componentes/Comunes.jsx'
import Mantenimiento from '../componentes/Mantenimiento.jsx'

function Formulario({ fila, onCerrar, onGuardado }) {
  const { valores, campo } = useFormulario({ nombre: fila?.nombre ?? '' })
  const { enviando, error, enviar } = useEnvio()
  const titulo = fila ? 'Editar estado' : 'Nuevo estado'

  const guardar = evento => {
    evento.preventDefault()
    enviar(async () => {
      await api(fila ? `/api/estados/${fila.idEstado}` : '/api/estados',
        { metodo: fila ? 'PUT' : 'POST', cuerpo: valores })
      onGuardado(`El estado se ${fila ? 'actualizo' : 'creo'} correctamente.`)
    })
  }

  return (
    <Modal titulo={titulo} onCerrar={onCerrar}>
      <form onSubmit={guardar}>
        <Encabezado titulo={titulo} onCerrar={onCerrar} />
        <div className="modal-body">
          {error && <div className="alert alert-danger">{error}</div>}
          <label className="form-label">Nombre</label>
          <input className="form-control" required {...campo('nombre')} />
        </div>
        <Pie onCerrar={onCerrar} enviando={enviando} texto={fila ? 'Guardar cambios' : 'Guardar estado'} />
      </form>
    </Modal>
  )
}

export default function Estados() {
  return (
    <Mantenimiento
      titulo="Estados de solicitudes"
      textoNuevo="Nuevo estado"
      url="/api/estados"
      urlLista="/api/estados/pagina"
      tamano={5}
      id="idEstado"
      etiquetaPaginas="Paginacion de estados"
      columnas={['Identificador', 'Nombre']}
      celdas={fila => <><td>{fila.idEstado}</td><td>{fila.nombre}</td></>}
      edicionDeshabilitada={fila => fila.idEstado === 1}
      tituloEliminar="Eliminar estado"
      preguntaEliminar={fila => <>¿Desea eliminar el estado <strong>{fila.nombre}</strong>?</>}
      mensajeEliminado="El estado se elimino correctamente."
      Formulario={Formulario}
    />
  )
}
