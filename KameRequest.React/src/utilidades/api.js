// Unico punto de comunicacion con KameRequest.Api.
const URL_BASE = (import.meta.env.VITE_API_URL ?? 'http://localhost:5090').replace(/\/$/, '')
const LLAVE = 'kamerequest.sesion'

export function leerSesion() {
  try {
    const sesion = JSON.parse(localStorage.getItem(LLAVE))
    return sesion && new Date(sesion.expira) > new Date() ? sesion : null
  } catch {
    return null
  }
}

export function guardarSesion(sesion) {
  if (sesion) localStorage.setItem(LLAVE, JSON.stringify(sesion))
  else localStorage.removeItem(LLAVE)
  sessionStorage.removeItem(LLAVE)
  window.dispatchEvent(new Event('sesion'))
}

export class ErrorApi extends Error {
  constructor(mensaje, estado) {
    super(mensaje)
    this.estado = estado
  }
}

export async function api(ruta, { metodo = 'GET', cuerpo, signal } = {}) {
  const sesion = leerSesion()
  const headers = {}
  if (sesion) headers.Authorization = `Bearer ${sesion.token}`
  if (cuerpo !== undefined) headers['Content-Type'] = 'application/json'

  let respuesta
  try {
    respuesta = await fetch(URL_BASE + ruta, {
      method: metodo,
      headers,
      body: cuerpo === undefined ? undefined : JSON.stringify(cuerpo),
      signal
    })
  } catch (error) {
    if (error.name === 'AbortError') throw error
    throw new ErrorApi('No fue posible conectar con el servidor.', 0)
  }

  // Token vencido o cuenta desactivada: se vuelve al inicio de sesion.
  if (respuesta.status === 401) guardarSesion(null)

  const texto = await respuesta.text()
  let datos = null
  try { datos = texto ? JSON.parse(texto) : null } catch { /* respuesta sin JSON */ }

  if (!respuesta.ok) {
    const porDefecto = respuesta.status === 404
      ? 'No se encontró el registro solicitado.'
      : respuesta.status === 401 && ruta === '/api/autenticacion/sesion'
        ? 'Usuario y/o contraseña incorrectos.'
        : 'No fue posible completar la solicitud.'
    throw new ErrorApi(datos?.mensaje ?? porDefecto, respuesta.status)
  }
  return datos
}
