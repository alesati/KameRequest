import { api } from '../utilidades/api.js'
import { useEnvio, useFormulario } from '../utilidades/hooks.js'
import { Encabezado, Modal, Pie } from '../componentes/Comunes.jsx'
import Mantenimiento from '../componentes/Mantenimiento.jsx'

function Formulario({ fila, onCerrar, onGuardado }) {
  const { valores, campo } = useFormulario({ nombre: fila?.nombre ?? '', email: fila?.email ?? '' })
  const { enviando, error, enviar } = useEnvio()
  const titulo = fila ? 'Editar representante' : 'Nuevo representante'

  const guardar = evento => {
    evento.preventDefault()
    enviar(async () => {
      await api(fila ? `/api/representantes/${fila.idRepresentante}` : '/api/representantes',
        { metodo: fila ? 'PUT' : 'POST', cuerpo: valores })
      onGuardado(`El representante se ${fila ? 'actualizo' : 'creo'} correctamente.`)
    })
  }

  return (
    <Modal titulo={titulo} onCerrar={onCerrar}>
      <form onSubmit={guardar}>
        <Encabezado titulo={titulo} onCerrar={onCerrar} />
        <div className="modal-body">
          {error && <div className="alert alert-danger">{error}</div>}
          <div className="mb-3">
            <label className="form-label">Nombre</label>
            <input className="form-control" required {...campo('nombre')} />
          </div>
          <div>
            <label className="form-label">Correo</label>
            <input type="email" className="form-control" required {...campo('email')} />
          </div>
        </div>
        <Pie onCerrar={onCerrar} enviando={enviando} texto={fila ? 'Guardar cambios' : 'Guardar representante'} />
      </form>
    </Modal>
  )
}

export default function Representantes() {
  return (
    <Mantenimiento
      titulo="Representantes"
      textoNuevo="Nuevo representante"
      url="/api/representantes"
      urlLista="/api/representantes/pagina"
      tamano={10}
      id="idRepresentante"
      etiquetaPaginas="Paginacion de representantes"
      columnas={['Nombre', 'Correo']}
      celdas={fila => <><td>{fila.nombre}</td><td>{fila.email}</td></>}
      tituloEliminar="Eliminar representante"
      preguntaEliminar={fila => <>¿Desea eliminar a <strong>{fila.nombre}</strong>?</>}
      mensajeEliminado="El representante se elimino correctamente."
      Formulario={Formulario}
    />
  )
}
