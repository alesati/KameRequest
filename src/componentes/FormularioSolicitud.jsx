import { api } from '../utilidades/api.js'
import { useEnvio, useFormulario } from '../utilidades/hooks.js'
import { fechaInput, hoy } from '../utilidades/formato.js'
import { Encabezado, Modal, Pie } from './Comunes.jsx'

// Modal para crear (sin solicitud) o editar una solicitud.
export default function FormularioSolicitud({ solicitud, representantes, estados, onCerrar, onGuardada }) {
  const esEdicion = Boolean(solicitud)
  const { valores, campo } = useFormulario({
    consecutivoOficio: solicitud?.consecutivoOficio ?? '',
    titulo: solicitud?.titulo ?? '',
    descripcion: solicitud?.descripcion ?? '',
    idRepresentante: esEdicion ? solicitud.idRepresentante ?? representantes[0]?.idRepresentante ?? '' : '',
    idEstado: solicitud?.idEstado ?? 0,
    fechaIngreso: esEdicion ? fechaInput(solicitud.fechaIngreso) : hoy(),
    fechaRespuesta: fechaInput(solicitud?.fechaRespuesta),
    fechaInicio: fechaInput(solicitud?.fechaInicio),
    documentoRespuesta: solicitud?.documentoRespuesta ?? '',
    documentoInicio: solicitud?.documentoInicio ?? '',
    observaciones: solicitud?.observaciones ?? ''
  })
  const { enviando, error, enviar } = useEnvio()
  const titulo = esEdicion ? 'Editar solicitud' : 'Nueva solicitud'

  const guardar = evento => {
    evento.preventDefault()
    const cuerpo = {
      ...valores,
      idRepresentante: valores.idRepresentante === '' ? null : Number(valores.idRepresentante),
      idEstado: Number(valores.idEstado),
      // Los textos opcionales vacios se guardan como nulos, igual que en el original.
      descripcion: valores.descripcion || null,
      documentoRespuesta: valores.documentoRespuesta || null,
      documentoInicio: valores.documentoInicio || null,
      observaciones: valores.observaciones || null,
      fechaRespuesta: valores.fechaRespuesta || null,
      fechaInicio: valores.fechaInicio || null
    }
    enviar(async () => {
      await api(esEdicion ? `/api/solicitudes/${solicitud.idSolicitud}` : '/api/solicitudes',
        { metodo: esEdicion ? 'PUT' : 'POST', cuerpo })
      onGuardada()
    })
  }

  const entrada = (columna, etiqueta, nombre, extra = {}) => (
    <div className={columna}>
      <label className="form-label">{etiqueta}</label>
      <input className="form-control" {...campo(nombre)} {...extra} />
    </div>
  )
  const area = (etiqueta, nombre) => (
    <div className="col-12">
      <label className="form-label">{etiqueta}</label>
      <textarea className="form-control" rows="2" {...campo(nombre)} />
    </div>
  )
  const representante = (
    <div className="col-md-6">
      <label className="form-label">Representante</label>
      <select className="form-select" required={!esEdicion} {...campo('idRepresentante')}>
        {!esEdicion && <option value="">Seleccione...</option>}
        {representantes.map(r => <option key={r.idRepresentante} value={r.idRepresentante}>{r.nombre}</option>)}
      </select>
    </div>
  )

  return (
    <Modal titulo={titulo} onCerrar={onCerrar} className="modal-solicitud-form" dialogo="modal-xl modal-dialog-scrollable">
      <form onSubmit={guardar} className="d-flex flex-column h-100">
        <Encabezado titulo={titulo} onCerrar={onCerrar} />
        <div className="modal-body">
          {error && <div className="alert alert-danger">{error}</div>}
          <div className="row g-3">
            {entrada('col-md-4', 'Consecutivo de oficio', 'consecutivoOficio', { required: true })}
            {entrada('col-md-8', 'Título', 'titulo', { required: true })}
            {area('Descripción', 'descripcion')}
            {representante}
            {esEdicion && (
              <div className="col-md-6">
                <label className="form-label">Estado</label>
                <select className="form-select" {...campo('idEstado')}>
                  {estados.map(e => <option key={e.idEstado} value={e.idEstado}>{e.nombre}</option>)}
                </select>
              </div>
            )}
            {entrada(esEdicion ? 'col-md-4' : 'col-md-6', 'Fecha de ingreso', 'fechaIngreso', { type: 'date', required: true })}
            {entrada('col-md-4', 'Fecha de respuesta', 'fechaRespuesta', { type: 'date' })}
            {entrada('col-md-4', 'Fecha de inicio', 'fechaInicio', { type: 'date' })}
            {!esEdicion && (
              <div className="col-md-4">
                <label className="form-label">Estado inicial</label>
                <input className="form-control" value="Nueva" readOnly />
              </div>
            )}
            {entrada('col-md-6', 'Documento de respuesta', 'documentoRespuesta')}
            {entrada('col-md-6', 'Documento de inicio', 'documentoInicio')}
            {area('Observaciones', 'observaciones')}
          </div>
        </div>
        <Pie onCerrar={onCerrar} enviando={enviando} texto={esEdicion ? 'Guardar cambios' : 'Guardar solicitud'} />
      </form>
    </Modal>
  )
}
