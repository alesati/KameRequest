import { useEffect, useState } from 'react'
import { leerSesion } from './utilidades/api.js'
import { navegar, useRuta, Enlace } from './utilidades/rutas.jsx'
import Layout from './componentes/Layout.jsx'
import IniciarSesion from './paginas/IniciarSesion.jsx'
import Inicio from './paginas/Inicio.jsx'
import Solicitudes from './paginas/Solicitudes.jsx'
import Mantenimientos from './paginas/Mantenimientos.jsx'
import Representantes from './paginas/Representantes.jsx'
import Usuarios from './paginas/Usuarios.jsx'
import Estados from './paginas/Estados.jsx'
import TareasPorUsuario from './paginas/TareasPorUsuario.jsx'
import TareasPorSolicitud from './paginas/TareasPorSolicitud.jsx'
import FacturacionMes from './paginas/FacturacionMes.jsx'

const LOGIN = '/cuenta/iniciarsesion'

const PAGINAS = {
  '/': ['Inicio', Inicio],
  '/solicitudes': ['Solicitudes', Solicitudes],
  '/mantenimientos': ['Mantenimientos', Mantenimientos],
  '/representantes': ['Representantes', Representantes],
  '/usuarios': ['Usuarios', Usuarios],
  '/estados': ['Estados de solicitudes', Estados],
  '/reportes/tareasporusuario': ['Reporte de Tareas por Usuario', TareasPorUsuario],
  '/reportes/tareasporsolicitud': ['Reporte de Tareas por Solicitud', TareasPorSolicitud],
  '/reportes/facturacionmes': ['Reporte de Facturacion Mensual', FacturacionMes]
}

export default function App() {
  const { ruta, parametros, version } = useRuta()
  const [sesion, setSesion] = useState(leerSesion)

  useEffect(() => {
    const actualizar = () => setSesion(leerSesion())
    window.addEventListener('sesion', actualizar)
    window.addEventListener('storage', actualizar)
    return () => {
      window.removeEventListener('sesion', actualizar)
      window.removeEventListener('storage', actualizar)
    }
  }, [])

  const normalizada = ruta.toLowerCase().replace(/(.)\/$/, '$1')
  const esLogin = normalizada === LOGIN
  const [titulo, Pagina] = PAGINAS[normalizada] ?? []

  useEffect(() => {
    document.title = `${esLogin ? 'Iniciar sesion' : titulo ?? 'No encontrada'} - KameRequest`
    if (!sesion && !esLogin) {
      // La raiz va al login limpio; las demas rutas muestran el aviso, igual que el original.
      const aviso = normalizada === '/' ? '' : '?mensaje=sesion'
      navegar('/Cuenta/IniciarSesion' + aviso, { reemplazar: true })
    } else if (sesion && esLogin) {
      navegar('/', { reemplazar: true })
    }
  }, [sesion, normalizada, esLogin, titulo])

  if (!sesion) {
    return esLogin ? <main><IniciarSesion avisoSesion={parametros.get('mensaje') === 'sesion'} /></main> : null
  }
  if (esLogin) return null

  return (
    <Layout ruta={ruta} nombre={sesion.usuario.nombreCompleto}>
      {Pagina
        ? <Pagina key={normalizada} sesion={sesion} parametros={parametros} version={version} />
        : <div className="container py-4"><h1>Página no encontrada</h1><Enlace a="/" className="btn btn-outline-secondary">Regresar</Enlace></div>}
    </Layout>
  )
}
