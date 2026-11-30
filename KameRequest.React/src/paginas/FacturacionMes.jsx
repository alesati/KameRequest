import { api } from '../utilidades/api.js'
import { useCarga } from '../utilidades/hooks.js'
import { colones } from '../utilidades/formato.js'
import { Filtros, leerPeriodo } from '../componentes/Reporte.jsx'
import { Mensajes } from '../componentes/Comunes.jsx'

// La API entrega 10 filas por llamada y la pantalla original las muestra todas.
async function cargarTodo({ mes, anio }, signal) {
  const pedir = pagina => api(`/api/reportes/facturacion-mensual?mes=${mes}&anio=${anio}&pagina=${pagina}&tamano=10`, { signal })
  const primera = await pedir(1)
  const filas = [...primera.datos]
  for (let pagina = 2; filas.length < primera.cantidad; pagina++) {
    const siguiente = await pedir(pagina)
    if (siguiente.datos.length === 0) break
    filas.push(...siguiente.datos)
  }
  return { filas, totales: primera.totales }
}

export default function FacturacionMes({ parametros, version }) {
  const periodo = leerPeriodo(parametros)
  const { datos, error, cargando } = useCarga(signal => cargarTodo(periodo, signal), [version])

  return (
    <div className="container-fluid mt-4 px-4 reportes-page">
      <div className="d-flex justify-content-between align-items-center mb-3"><h2>Reporte de Facturacion Mensual</h2></div>
      <Filtros key={version} parametros={parametros} columnaMes="col-md-3" columnaBoton="col-md-2" claseBoton="w-200" />

      <Mensajes error={error} />
      {cargando && <p className="text-muted">Cargando...</p>}
      {!cargando && datos && (
        <div className="card shadow-sm">
          <div className="card-body">
            <div className="table-responsive">
              <table className="table table-bordered table-striped align-middle text-center">
                <thead className="table-dark">
                  <tr>
                    <th>Conscutivo del oficio</th><th>Titulo de la solicitud</th><th>Mes</th><th>Año</th>
                    <th>Monto</th><th>IVA</th><th>Total</th>
                  </tr>
                </thead>
                <tbody>
                  {datos.filas.length > 0 ? datos.filas.map((item, i) => (
                    <tr key={i}>
                      <td>{item.consecutivoOficio}</td>
                      <td>{item.titulo}</td>
                      <td>{item.mes}</td>
                      <td>{item.anio}</td>
                      <td className="fw-bold">{colones(item.monto)}</td>
                      <td className="fw-bold">{colones(item.iva)}</td>
                      <td className="fw-bold">{colones(item.total)}</td>
                    </tr>
                  )) : (
                    <tr><td colSpan="7" className="text-center py-4 text-muted">No se encontró facturacion para el mes y año seleccionado.</td></tr>
                  )}
                </tbody>
                {datos.filas.length > 0 && (
                  <tfoot>
                    <tr className="table-info fw-bold">
                      <td colSpan="4" className="text-start fs-7">Totales:</td>
                      <td className="fs-6 text-primary">{colones(datos.totales.subtotal)}</td>
                      <td className="fs-6 text-primary">{colones(datos.totales.iva)}</td>
                      <td className="fs-6 text-primary">{colones(datos.totales.total)}</td>
                    </tr>
                  </tfoot>
                )}
              </table>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
