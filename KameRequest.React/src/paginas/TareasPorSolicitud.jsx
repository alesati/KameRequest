import { api } from '../utilidades/api.js'
import { useCarga } from '../utilidades/hooks.js'
import { Filtros, ResultadoTareas, leerPeriodo } from '../componentes/Reporte.jsx'
import { Mensajes } from '../componentes/Comunes.jsx'

export default function TareasPorSolicitud({ parametros, version }) {
  const id = Number(parametros.get('IdSolicitudSeleccionada') ?? 0)
  const periodo = leerPeriodo(parametros)
  const solicitudes = useCarga(signal => api('/api/reportes/solicitudes', { signal }), [])
  const reporte = useCarga(async signal => id > 0
    ? api(`/api/reportes/tareas-por-solicitud?idSolicitud=${id}&mes=${periodo.mes}&anio=${periodo.anio}`, { signal })
    : null, [version])

  const info = reporte.datos?.solicitud
  const titulo = info ? `${info.consecutivoOficio} - ${info.titulo}` : 'Solicitud Seleccionada'

  return (
    <div className="container-fluid mt-4 px-4 reportes-page">
      <div className="d-flex justify-content-between align-items-center mb-3"><h2>Reporte de Tareas por Solicitud</h2></div>
      <Mensajes error={solicitudes.error} />
      <Filtros key={`${version}-${Boolean(solicitudes.datos)}`} parametros={parametros}
        columnaMes="col-md-2" columnaBoton="col-md-3" claseBoton="w-100"
        selector={{
          nombre: 'IdSolicitudSeleccionada', etiqueta: 'Solicitud', columna: 'col-md-5', vacio: '-- Seleccione una solicitud --',
          opciones: (solicitudes.datos ?? []).map(s => ({ valor: s.idSolicitud, texto: `${s.consecutivoOficio} - ${s.titulo}` }))
        }} />
      {id > 0 && (
        <ResultadoTareas titulo={titulo} periodo={periodo} carga={reporte}
          vacio="No se encontraron tareas registradas para esta solicitud en el mes y año seleccionados."
          etiquetaTotal="TOTAL HORAS INVERTIDAS POR TODOS LOS USUARIOS:" />
      )}
    </div>
  )
}
