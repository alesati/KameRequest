import { useState } from 'react'
import { api } from '../utilidades/api.js'
import { useCarga } from '../utilidades/hooks.js'
import { Filtros, ResultadoTareas, leerPeriodo } from '../componentes/Reporte.jsx'
import { Mensajes } from '../componentes/Comunes.jsx'

export default function TareasPorUsuario({ parametros, version }) {
  return <ReporteUsuario key={version} parametros={parametros} version={version} />
}

function ReporteUsuario({ parametros, version }) {
  const [pagina, setPagina] = useState(1)
  const usuario = parametros.get('UsuarioSeleccionado') ?? ''
  const periodo = leerPeriodo(parametros)
  const usuarios = useCarga(signal => api('/api/reportes/usuarios-con-tareas', { signal }), [])
  const reporte = useCarga(async signal => usuario
    ? api(`/api/reportes/tareas-por-usuario?${new URLSearchParams({ nombreUsuario: usuario, mes: periodo.mes, anio: periodo.anio, pagina, tamano: 10 })}`, { signal })
    : null, [version, pagina])

  return (
    <div className="container-fluid mt-4 px-4 reportes-page">
      <div className="d-flex justify-content-between align-items-center mb-3"><h2>Reporte de Tareas por Usuario</h2></div>
      <Mensajes error={usuarios.error} />
      {/* La llave vuelve a crear el formulario cuando llegan las opciones o cambia la busqueda. */}
      <Filtros key={`${version}-${Boolean(usuarios.datos)}`} parametros={parametros}
        columnaMes="col-md-3" columnaBoton="col-md-2" claseBoton="w-100"
        selector={{
          nombre: 'UsuarioSeleccionado', etiqueta: 'Usuario', columna: 'col-md-4', vacio: '-- Seleccione un usuario --',
          opciones: (usuarios.datos ?? []).map(u => ({ valor: u, texto: u }))
        }} />
      {usuario && (
        <ResultadoTareas titulo={usuario} periodo={periodo} carga={reporte}
          vacio="No se encontraron tareas registradas para este usuario en el mes y año seleccionados."
          etiquetaTotal="TOTAL HORAS INVERTIDAS:"
          paginacion={{ pagina, total: Math.ceil((reporte.datos?.cantidad ?? 0) / 10), onCambiar: setPagina }} />
      )}
    </div>
  )
}

