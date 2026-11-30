import { useCallback, useEffect, useRef, useState } from 'react'
import { api } from './api.js'

// Carga datos y descarta las respuestas que llegan tarde.
export function useCarga(cargar, dependencias) {
  const [estado, setEstado] = useState({ datos: null, error: '', cargando: true })
  const [vuelta, setVuelta] = useState(0)

  useEffect(() => {
    const control = new AbortController()
    setEstado(previo => ({ ...previo, error: '', cargando: true }))
    cargar(control.signal)
      .then(datos => { if (!control.signal.aborted) setEstado({ datos, error: '', cargando: false }) })
      .catch(error => { if (!control.signal.aborted) setEstado({ datos: null, error: error.message, cargando: false }) })
    return () => control.abort()
  }, [...dependencias, vuelta])

  const recargar = useCallback(() => setVuelta(v => v + 1), [])
  return { ...estado, recargar }
}

// Listado paginado. Si la pagina queda vacia despues de eliminar, retrocede.
export function usePagina(url, tamano) {
  const [pagina, setPagina] = useState(1)
  const carga = useCarga(signal => api(`${url}?pagina=${pagina}&tamano=${tamano}`, { signal }), [url, pagina, tamano])
  const totalPaginas = Math.max(1, Math.ceil((carga.datos?.total ?? 0) / tamano))

  useEffect(() => {
    if (!carga.cargando && carga.datos && pagina > totalPaginas) setPagina(totalPaginas)
  }, [carga.cargando, carga.datos, pagina, totalPaginas])

  const volverAlInicio = () => { if (pagina === 1) carga.recargar(); else setPagina(1) }
  return { ...carga, filas: carga.datos?.datos ?? [], pagina, setPagina, totalPaginas, volverAlInicio }
}

// Evita envios dobles y guarda el mensaje de error de un formulario.
export function useEnvio() {
  const [enviando, setEnviando] = useState(false)
  const [error, setError] = useState('')
  const ocupado = useRef(false)

  const enviar = async accion => {
    if (ocupado.current) return
    ocupado.current = true
    setEnviando(true)
    setError('')
    try {
      await accion()
    } catch (fallo) {
      setError(fallo.message)
    } finally {
      ocupado.current = false
      setEnviando(false)
    }
  }
  return { enviando, error, setError, enviar }
}

// Estado de un formulario: campo('nombre') devuelve value y onChange.
export function useFormulario(inicial) {
  const [valores, setValores] = useState(inicial)
  const campo = nombre => ({
    name: nombre,
    value: valores[nombre] ?? '',
    onChange: e => { const { value } = e.target; setValores(v => ({ ...v, [nombre]: value })) }
  })
  return { valores, campo }
}
