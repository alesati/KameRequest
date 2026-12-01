import { useFormulario } from '../utilidades/hooks.js'
import { fecha, fechaInput, hoy, numero } from '../utilidades/formato.js'
import { Acciones, Contenedor, Panel, PanelEliminar, useGestion } from './Gestion.jsx'

export default function Tareas({ idSolicitud, nombreUsuario }) {
  const gestion = useGestion(idSolicitud, 'tareas')
  const { formulario, abrir, cerrar, ejecutar } = gestion

  return (
    <Contenedor
      gestion={gestion}
      tituloTabla="Tareas Asociadas"
      textoNuevo="Nueva tarea"
      etiquetaPaginas="Paginacion de tareas"
      vacio="No hay tareas registradas para esta solicitud."
      encabezados={[
        <th key="f">Fecha</th>,
        <th key="d" className="text-start">Descripción</th>,
        <th key="u">Usuario</th>,
        <th key="h">Horas Invertidas</th>,
        <th key="a" style={{ width: 140 }}>Acciones</th>
      ]}
      filas={gestion.lista.filas.map(tarea => (
        <tr key={tarea.idTarea}>
          <td>{fecha(tarea.fecha)}</td>
          <td className="text-start">{tarea.descripcion}</td>
          <td><span className="badge bg-info text-dark">{tarea.usuario}</span></td>
          <td className="fw-bold">{numero(tarea.horasInvertidas)}</td>
          <td>
            <Acciones onEditar={() => abrir({ tipo: 'editar', tarea })} onEliminar={() => abrir({ tipo: 'eliminar', tarea })} />
          </td>
        </tr>
      ))}
    >
      {formulario?.tipo === 'nuevo' && (
        <FormularioTarea key="nuevo" gestion={gestion} usuario={nombreUsuario}
          onGuardar={cuerpo => ejecutar('', 'POST', cuerpo)} />
      )}
      {formulario?.tipo === 'editar' && (
        <FormularioTarea key={formulario.tarea.idTarea} gestion={gestion} tarea={formulario.tarea}
          usuario="Usuario asignado al crear la tarea"
          onGuardar={cuerpo => ejecutar(`/${formulario.tarea.idTarea}`, 'PUT', cuerpo)} />
      )}
      {formulario?.tipo === 'eliminar' && (
        <PanelEliminar titulo="Eliminar tarea" gestion={{ ...gestion, cerrar }}
          onConfirmar={() => ejecutar(`/${formulario.tarea.idTarea}`, 'DELETE')} />
      )}
    </Contenedor>
  )
}

function FormularioTarea({ gestion, tarea, usuario, onGuardar }) {
  const { valores, campo } = useFormulario({
    descripcion: tarea?.descripcion ?? '',
    fecha: tarea ? fechaInput(tarea.fecha) : hoy(),
    horasInvertidas: tarea?.horasInvertidas ?? ''
  })

  const guardar = evento => {
    evento.preventDefault()
    onGuardar({ ...valores, horasInvertidas: Number(valores.horasInvertidas) })
  }

  return (
    <Panel titulo={tarea ? 'Editar tarea' : 'Nueva tarea'} color={tarea ? 'bg-primary text-white' : 'bg-success text-white'} onCerrar={gestion.cerrar}>
      <form onSubmit={guardar}>
        <div className="gestion-formulario-body">
          <div className="mb-3">
            <label className="form-label">Descripción de la Tarea</label>
            <textarea className="form-control" rows="3" required {...campo('descripcion')}
              placeholder={tarea ? undefined : 'Escriba el detalle del trabajo realizado...'} />
          </div>
          <div className="row">
            <div className="col-md-4 mb-3">
              <label className="form-label">Fecha</label>
              <input type="date" className="form-control" required {...campo('fecha')} />
            </div>
            <div className="col-md-4 mb-3">
              <label className="form-label">Usuario</label>
              <input type="text" className="form-control" value={usuario} readOnly />
            </div>
            <div className="col-md-4 mb-3">
              <label className="form-label">Horas Invertidas</label>
              <input type="number" step="0.01" className="form-control" required placeholder="0.00" {...campo('horasInvertidas')} />
            </div>
          </div>
        </div>
        <div className="gestion-formulario-footer">
          <button type="button" className="btn btn-secondary" onClick={gestion.cerrar}>Cancelar</button>
          <button type="submit" className={`btn ${tarea ? 'btn-primary' : 'btn-success'}`} disabled={gestion.enviando}>
            {tarea ? 'Actualizar Cambios' : 'Guardar Tarea'}
          </button>
        </div>
      </form>
    </Panel>
  )
}
