import { api } from '../utilidades/api.js'
import { useEnvio, useFormulario } from '../utilidades/hooks.js'
import { Encabezado, Modal, Pie } from '../componentes/Comunes.jsx'
import Mantenimiento from '../componentes/Mantenimiento.jsx'

const ESTADOS = ['Activo', 'Inactivo', 'Bloqueado']
const opciones = ESTADOS.map(e => <option key={e} value={e}>{e}</option>)

const cambiarEstado = (id, estado) => api(`/api/usuarios/${id}/estado`, { metodo: 'PUT', cuerpo: { estado } })

function SelectorEstado({ usuario, terminar }) {
  const { enviando, enviar } = useEnvio()
  const cambiar = evento => {
    const estado = evento.target.value
    enviar(async () => {
      try {
        await cambiarEstado(usuario.idUsuario, estado)
        terminar('El estado del usuario se actualizo')
      } catch (fallo) {
        terminar('', fallo.message)
      }
    })
  }
  return (
    <select aria-label={`Estado de ${usuario.nombreUsuario}`} className="form-select form-select-sm"
      value={usuario.estado} disabled={enviando} onChange={cambiar}>
      {opciones}
    </select>
  )
}

function Formulario({ fila, onCerrar, onGuardado }) {
  const { valores, campo } = useFormulario({
    nombreUsuario: fila?.nombreUsuario ?? '',
    nombreCompleto: fila?.nombreCompleto ?? '',
    correo: fila?.correo ?? '',
    estado: fila?.estado ?? 'Activo',
    contrasena: ''
  })
  const { enviando, error, enviar } = useEnvio()
  const titulo = fila ? 'Editar usuario' : 'Nuevo usuario'

  const guardar = evento => {
    evento.preventDefault()
    const { estado, ...datos } = valores
    enviar(async () => {
      if (!fila) {
        await api('/api/usuarios', { metodo: 'POST', cuerpo: datos })
        onGuardado('Usuario creado correctamente')
        return
      }
      // La API separa los datos de la cuenta y su estado en dos rutas.
      await api(`/api/usuarios/${fila.idUsuario}`, { metodo: 'PUT', cuerpo: datos })
      if (estado !== fila.estado) {
        try {
          await cambiarEstado(fila.idUsuario, estado)
        } catch (fallo) {
          throw new Error(`Los datos del usuario se actualizaron, pero no se pudo cambiar su estado: ${fallo.message}`)
        }
      }
      onGuardado('Usuario actualizado correctamente')
    })
  }

  const entrada = (etiqueta, nombre, extra) => (
    <div className="col-md-6">
      <label className="form-label">{etiqueta}</label>
      <input className="form-control" required {...campo(nombre)} {...extra} />
    </div>
  )

  return (
    <Modal titulo={titulo} onCerrar={onCerrar} dialogo="modal-lg modal-dialog-scrollable">
      <form onSubmit={guardar}>
        <Encabezado titulo={titulo} onCerrar={onCerrar} />
        <div className="modal-body">
          {error && <div className="alert alert-danger">{error}</div>}
          <div className="row g-3">
            {entrada('Nombre de usuario', 'nombreUsuario')}
            {entrada('Nombre completo', 'nombreCompleto')}
            {entrada('Correo', 'correo', { type: 'email' })}
            {fila ? (
              <>
                <div className="col-md-6">
                  <label className="form-label">Estado</label>
                  <select className="form-select" {...campo('estado')}>{opciones}</select>
                </div>
                <div className="col-12">
                  <label className="form-label">Nueva contraseña <span className="text-muted">(opcional)</span></label>
                  <input type="password" className="form-control" autoComplete="new-password" {...campo('contrasena')} />
                </div>
              </>
            ) : entrada('Contraseña', 'contrasena', { type: 'password', autoComplete: 'new-password' })}
          </div>
        </div>
        <Pie onCerrar={onCerrar} enviando={enviando} texto={fila ? 'Guardar cambios' : 'Guardar usuario'} />
      </form>
    </Modal>
  )
}

export default function Usuarios() {
  return (
    <Mantenimiento
      titulo="Usuarios"
      textoNuevo="Nuevo usuario"
      url="/api/usuarios"
      tamano={10}
      id="idUsuario"
      etiquetaPaginas="Paginacion de usuarios"
      columnas={['Nombre de usuario', 'Nombre completo', 'Correo', 'Estado']}
      celdas={(fila, terminar) => (
        <>
          <td>{fila.nombreUsuario}</td>
          <td>{fila.nombreCompleto}</td>
          <td>{fila.correo}</td>
          <td><SelectorEstado usuario={fila} terminar={terminar} /></td>
        </>
      )}
      tituloEliminar="Eliminar usuario"
      preguntaEliminar={fila => <>¿Desea eliminar el usuario <strong>{fila.nombreUsuario}</strong>?</>}
      mensajeEliminado="El usuario se elimino correctamente"
      Formulario={Formulario}
    />
  )
}
