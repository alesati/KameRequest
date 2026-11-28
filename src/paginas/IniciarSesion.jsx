import { useState } from 'react'
import { api, guardarSesion } from '../utilidades/api.js'
import { navegar } from '../utilidades/rutas.jsx'
import { useEnvio, useFormulario } from '../utilidades/hooks.js'

export default function IniciarSesion({ avisoSesion }) {
  const { valores, campo } = useFormulario({ nombreUsuario: '', contrasena: '' })
  const { enviando, error, enviar } = useEnvio()
  const [revisado, setRevisado] = useState(false)
  const [intentado, setIntentado] = useState(false)

  const entrar = evento => {
    evento.preventDefault()
    setRevisado(true)
    if (!valores.nombreUsuario.trim() || !valores.contrasena.trim()) return
    setIntentado(true)
    enviar(async () => {
      try {
        const sesion = await api('/api/autenticacion/sesion', { metodo: 'POST', cuerpo: valores })
        guardarSesion(sesion)
        navegar('/', { reemplazar: true })
      } catch (fallo) {
        // La API responde 401 sin indicar si la cuenta esta bloqueada o inactiva.
        if (fallo.estado === 401) throw new Error('Usuario y/o contraseña incorrectos.')
        if (fallo.estado === 400) throw fallo
        throw new Error('No fue posible iniciar sesion, revise la conexion con el servidor')
      }
    })
  }

  const resumen = error || (avisoSesion && !intentado ? 'Por favor inicie sesión para utilizar el sistema' : '')

  return (
    <div className="login-page">
      <div className="login-card">
        <img src="/img/logo-kamerequest.png" alt="Logo de KameRequest" className="login-logo" />
        <h1>Iniciar sesion</h1>
        <p className="text-muted">Ingrese sus datos para utilizar KameRequest.</p>

        <form onSubmit={entrar} noValidate>
          {resumen && <div className="text-danger mb-3" role="alert"><ul><li>{resumen}</li></ul></div>}
          <div className="mb-3">
            <label htmlFor="usuario" className="form-label">Usuario</label>
            <input id="usuario" className="form-control" autoComplete="username" {...campo('nombreUsuario')} />
            {revisado && !valores.nombreUsuario.trim() && <span className="text-danger">Digite su nombre de usuario</span>}
          </div>
          <div className="mb-3">
            <label htmlFor="contrasena" className="form-label">Contraseña</label>
            <input id="contrasena" type="password" className="form-control" autoComplete="current-password" {...campo('contrasena')} />
            {revisado && !valores.contrasena.trim() && <span className="text-danger">Digite su contraseña</span>}
          </div>
          <button className="btn btn-primary w-100" disabled={enviando}>Aceptar</button>
        </form>
      </div>
    </div>
  )
}
