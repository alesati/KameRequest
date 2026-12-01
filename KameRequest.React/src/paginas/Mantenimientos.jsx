import { Enlace } from '../utilidades/rutas.jsx'

const CATALOGOS = [
  ['/Representantes', 'Representantes', 'Administrar los datos de los representantes.'],
  ['/Usuarios', 'Usuarios', 'Administrar cuentas y estado de acceso.'],
  ['/Estados', 'Estados', 'Administrar estados para solicitudes.']
]

export default function Mantenimientos() {
  return (
    <div className="container py-4">
      <h1>Mantenimientos</h1>
      <p>Seleccione el catálogo que desea administrar.</p>

      <div className="list-group maintenance-list">
        {CATALOGOS.map(([ruta, nombre, detalle]) => (
          <Enlace key={ruta} a={ruta} className="list-group-item list-group-item-action">
            <strong>{nombre}</strong>
            <span>{detalle}</span>
          </Enlace>
        ))}
      </div>

      <Enlace a="/" className="btn btn-outline-secondary mt-3">Regresar</Enlace>
    </div>
  )
}
