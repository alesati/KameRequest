// Enrutador minimo basado en el historial del navegador.
import { useSyncExternalStore } from 'react'

let version = 0
const avisar = () => { version++; window.dispatchEvent(new Event('ruta')) }

window.addEventListener('popstate', avisar)

export function navegar(destino, { reemplazar = false } = {}) {
  window.history[reemplazar ? 'replaceState' : 'pushState'](null, '', destino)
  avisar()
  window.scrollTo(0, 0)
}

function suscribir(aviso) {
  window.addEventListener('ruta', aviso)
  return () => window.removeEventListener('ruta', aviso)
}

export function useRuta() {
  const actual = useSyncExternalStore(suscribir, () => version)
  return {
    ruta: window.location.pathname,
    parametros: new URLSearchParams(window.location.search),
    version: actual
  }
}

export function Enlace({ a, children, onClick, ...resto }) {
  return (
    <a
      href={a}
      {...resto}
      onClick={evento => {
        onClick?.(evento)
        if (evento.button !== 0 || evento.ctrlKey || evento.metaKey || evento.shiftKey) return
        evento.preventDefault()
        navegar(a)
      }}
    >
      {children}
    </a>
  )
}
