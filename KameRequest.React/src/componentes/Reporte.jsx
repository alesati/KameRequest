// Partes comunes de los tres reportes.
import { navegar } from '../utilidades/rutas.jsx'
import { useFormulario } from '../utilidades/hooks.js'
import { fecha, numero } from '../utilidades/formato.js'
import { Mensajes, Paginacion } from './Comunes.jsx'

const MESES = ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre']

export function leerPeriodo(parametros) {
  return {
    mes: Number(parametros.get('Mes') ?? new Date().getMonth() + 1),
    anio: Number(parametros.get('Anio') ?? new Date().getFullYear())
  }
}

// Formulario de busqueda. Los filtros viajan en la direccion, como en el original.
export function Filtros({ parametros, selector, columnaMes, columnaBoton, claseBoton }) {
  const periodo = leerPeriodo(parametros)
  const { valores, campo } = useFormulario({
    ...(selector && { [selector.nombre]: parametros.get(selector.nombre) ?? '' }),
    Mes: periodo.mes,
    Anio: periodo.anio
  })

  const buscar = evento => {
    evento.preventDefault()
    navegar(`${window.location.pathname}?${new URLSearchParams(valores)}`)
  }

  return (
    <div className="card shadow-sm mb-4">
      <div className="card-header bg-dark text-white"><h5 className="mb-0">Parámetros de Búsqueda</h5></div>
      <div className="card-body">
        <form onSubmit={buscar} className="row g-3 align-items-end">
          {selector && (
            <div className={selector.columna}>
              <label className="form-label fw-bold">{selector.etiqueta}</label>
              <select className="form-select" required {...campo(selector.nombre)}>
                <option value="">{selector.vacio}</option>
                {selector.opciones.map(o => <option key={o.valor} value={o.valor}>{o.texto}</option>)}
              </select>
            </div>
          )}
          <div className={columnaMes}>
            <label className="form-label fw-bold">Mes</label>
            <select className="form-select" required {...campo('Mes')}>
              {MESES.map((nombre, i) => <option key={nombre} value={i + 1}>{nombre}</option>)}
            </select>
          </div>
          <div className={columnaMes}>
            <label className="form-label fw-bold">Año</label>
            <input type="number" min="2000" max="2100" className="form-control" required {...campo('Anio')} />
          </div>
          <div className={columnaBoton}>
            <button type="submit" className={`btn btn-primary ${claseBoton}`}>Generar Reporte</button>
          </div>
        </form>
      </div>
    </div>
  )
}

export function ResultadoTareas({ titulo, periodo, carga, vacio, etiquetaTotal, paginacion }) {
  if (carga.error) return <Mensajes error={carga.error} />
  if (carga.cargando || !carga.datos) return <p className="text-muted">Cargando...</p>
  const { datos, totalHoras } = carga.datos

  return (
    <div className="card shadow-sm">
      <div className="card-header bg-secondary text-white d-flex justify-content-between align-items-center">
        <h5 className="mb-0">Resultados para: <strong>{titulo}</strong> ({periodo.mes}/{periodo.anio})</h5>
      </div>
      <div className="card-body">
        <div className="table-responsive">
          <table className="table table-bordered table-striped align-middle text-center">
            <thead className="table-dark">
              <tr>
                <th>Usuario</th><th>Fecha</th><th>Consecutivo</th><th>Título de la Solicitud</th>
                <th className="text-start">Descripción de la Tarea</th><th>Horas Invertidas</th>
              </tr>
            </thead>
            <tbody>
              {datos.length > 0 ? datos.map((item, i) => (
                <tr key={i}>
                  <td>{item.usuario}</td>
                  <td>{fecha(item.fecha)}</td>
                  <td><span className="badge bg-outline-dark text-dark border">{item.consecutivoOficio}</span></td>
                  <td className="text-start fw-bold">{item.tituloSolicitud}</td>
                  <td className="text-start">{item.descripcion}</td>
                  <td className="fw-bold">{numero(item.horasInvertidas)} hrs</td>
                </tr>
              )) : (
                <tr><td colSpan="6" className="text-center py-4 text-muted">{vacio}</td></tr>
              )}
            </tbody>
            {datos.length > 0 && (
              <tfoot>
                <tr className="table-info fw-bold">
                  <td colSpan="5" className="text-end fs-6">{etiquetaTotal}</td>
                  <td className="fs-6 text-primary">{numero(totalHoras)} hrs</td>
                </tr>
              </tfoot>
            )}
          </table>
        </div>
        {paginacion && (
          <Paginacion pagina={paginacion.pagina} total={paginacion.total}
            onCambiar={paginacion.onCambiar} etiqueta="Paginación del reporte de tareas" />
        )}
      </div>
    </div>
  )
}

