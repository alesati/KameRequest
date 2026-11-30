import { useEffect, useState } from 'react'
import { guardarSesion } from '../utilidades/api.js'
import { Enlace, navegar } from '../utilidades/rutas.jsx'

const ICONOS = {
  inicio: 'M3 12 12 4l9 8v8a1 1 0 0 1-1 1h-5v-6H9v6H4a1 1 0 0 1-1-1z',
  solicitudes: 'M6 3h9l4 4v14H6a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2Zm8 1v4h4M8 11h8v2H8zm0 4h8v2H8zm0 4h5v-2H8z',
  mantenimientos: 'm21 7-4-4-3 3 4 4zM3 21l5-1 10-10-4-4L4 16zm2.5-3.6 9.2-9.2 1.3 1.3-9.2 9.2-1.8.4z',
  porUsuario: 'M4 20h16v2H2V4h2zm3-3H5v-5h2zm5 0h-2V7h2zm5 0h-2V3h2z',
  tabla: 'M4 3h16v18H4zm3 4v2h2V7zm4 0v2h6V7zM7 11v2h2v-2zm4 0v2h6v-2zM7 15v2h2v-2zm4 0v2h6v-2z'
}

const MENU = [
  { ruta: '/', texto: 'Inicio', icono: ICONOS.inicio },
  { titulo: 'GESTIÓN' },
  { ruta: '/Solicitudes', texto: 'Solicitudes', icono: ICONOS.solicitudes, flecha: true },
  { titulo: 'MANTENIMIENTOS' },
  { ruta: '/Mantenimientos', texto: 'Mantenimientos', icono: ICONOS.mantenimientos, flecha: true },
  { titulo: 'REPORTE DE TAREAS' },
  { ruta: '/Reportes/TareasPorUsuario', texto: 'Tareas por Usuario', icono: ICONOS.porUsuario, flecha: true },
  { ruta: '/Reportes/TareasPorSolicitud', texto: 'Tareas por Solicitud', icono: ICONOS.tabla, flecha: true },
  { ruta: '/Reportes/FacturacionMes', texto: 'Facturacion por mes', icono: ICONOS.tabla, flecha: true }
]

export default function Layout({ ruta, nombre, children }) {
  const [abierto, setAbierto] = useState(false)

  useEffect(() => {
    document.body.classList.toggle('menu-activo', abierto)
    return () => document.body.classList.remove('menu-activo')
  }, [abierto])

  const activa = destino => destino !== '/' && ruta.toLowerCase().startsWith(destino.toLowerCase())

  const salir = () => {
    guardarSesion(null)
    navegar('/Cuenta/IniciarSesion')
  }

  return (
    <div className="app-shell">
      <aside id="menuLateral" className={`sidebar ${abierto ? 'menu-open' : ''}`}>
        <Enlace a="/" className="brand">
          <img src="/img/logo-kamerequest.png" alt="KameRequest" />
          <span>KameRequest</span>
        </Enlace>
        <nav className="sidebar-nav" aria-label="Menu principal">
          {MENU.map(opcion => opcion.titulo
            ? <span key={opcion.titulo} className="menu-title">{opcion.titulo}</span>
            : (
              <Enlace key={opcion.ruta} a={opcion.ruta} onClick={() => setAbierto(false)}
                className={`nav-link ${activa(opcion.ruta) ? 'active' : ''}`}>
                <span className="nav-icon" aria-hidden="true">
                  <svg viewBox="0 0 24 24"><path d={opcion.icono} /></svg>
                </span>
                <span>{opcion.texto}</span>
                {opcion.flecha && <span className="nav-arrow" aria-hidden="true">›</span>}
              </Enlace>
            ))}
        </nav>
      </aside>
      <button type="button" className="menu-backdrop" aria-label="Cerrar menu" onClick={() => setAbierto(false)} />
      <div className="main-area">
        <header className="topbar">
          <button type="button" className="menu-toggle" aria-label="Abrir menu" aria-controls="menuLateral"
            aria-expanded={abierto} onClick={() => setAbierto(v => !v)}>
            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 6h18v2H3zm0 5h18v2H3zm0 5h18v2H3z" /></svg>
            <span>Menu</span>
          </button>
          <div className="user-info">
            <span className="avatar" aria-label="Avatar del usuario">
              <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8Zm0 2c-4.42 0-8 2.24-8 5v1h16v-1c0-2.76-3.58-5-8-5Z" /></svg>
            </span>
            <span>{nombre}</span>
            <form onSubmit={e => { e.preventDefault(); salir() }}>
              <button className="btn btn-sm btn-outline-secondary">Salir</button>
            </form>
          </div>
        </header>
        <main className="content">{children}</main>
      </div>
    </div>
  )
}
