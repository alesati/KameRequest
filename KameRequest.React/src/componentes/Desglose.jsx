import { useFormulario } from '../utilidades/hooks.js'
import { colones, decimal, numero } from '../utilidades/formato.js'
import { Acciones, Contenedor, Panel, PanelEliminar, useGestion } from './Gestion.jsx'

export default function Desglose({ idSolicitud }) {
  const gestion = useGestion(idSolicitud, 'desgloses')
  const { formulario, abrir, ejecutar } = gestion

  return (
    <Contenedor
      gestion={gestion}
      tituloTabla="Desglose de la Solicitud"
      textoNuevo="Nuevo desglose"
      etiquetaPaginas="Paginacion de desgloses"
      vacio="No hay desgloses registrados para esta solicitud."
      encabezados={['Mes/Año', 'Horas', 'Monto (₡)', 'IVA (13%)', 'Total (₡)', '% Cobro', 'Observaciones', 'Acciones']
        .map(texto => <th key={texto} style={texto === 'Acciones' ? { width: 140 } : undefined}>{texto}</th>)}
      filas={gestion.lista.filas.map(item => (
        <tr key={item.idDesglose}>
          <td>{item.mes} / {item.anio}</td>
          <td>{decimal(item.horas)}</td>
          <td className="text-end">{numero(item.monto)}</td>
          <td className="text-end">{numero(item.iva)}</td>
          <td className="text-end fw-bold">{numero(item.total)}</td>
          <td>{decimal(item.porcentajeCobro)}%</td>
          <td className="text-start">{item.observaciones || '-'}</td>
          <td>
            <Acciones onEditar={() => abrir({ tipo: 'editar', item })} onEliminar={() => abrir({ tipo: 'eliminar', item })} />
          </td>
        </tr>
      ))}
    >
      {formulario?.tipo === 'nuevo' && (
        <FormularioDesglose key="nuevo" gestion={gestion} onGuardar={cuerpo => ejecutar('', 'POST', cuerpo)} />
      )}
      {formulario?.tipo === 'editar' && (
        <FormularioDesglose key={formulario.item.idDesglose} gestion={gestion} item={formulario.item}
          onGuardar={cuerpo => ejecutar(`/${formulario.item.idDesglose}`, 'PUT', cuerpo)} />
      )}
      {formulario?.tipo === 'eliminar' && (
        <PanelEliminar titulo="Eliminar desglose" gestion={gestion}
          onConfirmar={() => ejecutar(`/${formulario.item.idDesglose}`, 'DELETE')} />
      )}
    </Contenedor>
  )
}

function FormularioDesglose({ gestion, item, onGuardar }) {
  const { valores, campo } = useFormulario({
    mes: item?.mes ?? new Date().getMonth() + 1,
    anio: item?.anio ?? new Date().getFullYear(),
    horas: item?.horas ?? '',
    monto: item?.monto ?? '',
    porcentajeCobro: item?.porcentajeCobro ?? 100,
    observaciones: item?.observaciones ?? ''
  })
  const monto = Number(valores.monto) || 0

  const guardar = evento => {
    evento.preventDefault()
    onGuardar({
      mes: Number(valores.mes),
      anio: Number(valores.anio),
      horas: Number(valores.horas),
      monto: Number(valores.monto),
      porcentajeCobro: Number(valores.porcentajeCobro),
      observaciones: valores.observaciones || null
    })
  }

  const cifra = (columna, etiqueta, nombre, extra) => (
    <div className={`${columna} mb-3`}>
      <label className="form-label">{etiqueta}</label>
      <input type="number" className="form-control" required {...campo(nombre)} {...extra} />
    </div>
  )

  return (
    <Panel titulo={item ? 'Editar desglose' : 'Nuevo desglose'} color={item ? 'bg-primary text-white' : 'bg-success text-white'} onCerrar={gestion.cerrar}>
      <form onSubmit={guardar}>
        <div className="gestion-formulario-body">
          <div className="row">
            {cifra('col-md-6', 'Mes (1-12)', 'mes', { min: 1, max: 12 })}
            {cifra('col-md-6', 'Año', 'anio', { min: 2000, max: 2100 })}
          </div>
          <div className="row">
            {cifra('col-md-4', 'Horas', 'horas', { step: '0.01', placeholder: '0.00' })}
            {cifra('col-md-4', 'Monto (Sin IVA)', 'monto', { step: '0.01', placeholder: '0.00' })}
            {cifra('col-md-4', '% Cobro', 'porcentajeCobro', { step: '0.01' })}
          </div>

          <div className="row bg-light p-2 rounded mb-3 text-center">
            <div className="col-md-6">
              <small className="text-muted">IVA (13%):</small>
              <h6 className="text-primary mb-0">{colones(monto * 0.13)}</h6>
            </div>
            <div className="col-md-6">
              <small className="text-muted">Total (Monto + IVA):</small>
              <h6 className="text-primary mb-0">{colones(monto * 1.13)}</h6>
            </div>
          </div>

          <div className="mb-3">
            <label className="form-label">Observaciones</label>
            <textarea className="form-control" rows="2" placeholder={item ? undefined : 'Opcional...'} {...campo('observaciones')} />
          </div>
        </div>
        <div className="gestion-formulario-footer">
          <button type="button" className="btn btn-secondary" onClick={gestion.cerrar}>Cancelar</button>
          <button type="submit" className={`btn ${item ? 'btn-primary' : 'btn-success'}`} disabled={gestion.enviando}>
            {item ? 'Actualizar Cambios' : 'Guardar'}
          </button>
        </div>
      </form>
    </Panel>
  )
}
