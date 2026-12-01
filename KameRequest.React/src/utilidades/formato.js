// Mismos formatos que la aplicacion original (cultura es-CR).
const dosDecimales = new Intl.NumberFormat('es-CR', { minimumFractionDigits: 2, maximumFractionDigits: 2 })

export const numero = valor => dosDecimales.format(valor ?? 0)
export const colones = valor => '₡' + numero(valor)
export const decimal = valor => Number(valor ?? 0).toFixed(2).replace('.', ',')

// La API envia fechas como 2026-11-27T00:00:00; se corta el texto para no mover el dia por zona horaria.
export const fechaInput = valor => (valor ? valor.slice(0, 10) : '')
export const fecha = valor => (valor ? fechaInput(valor).split('-').reverse().join('/') : '')

export function aInput(date) {
  const dos = n => String(n).padStart(2, '0')
  return `${date.getFullYear()}-${dos(date.getMonth() + 1)}-${dos(date.getDate())}`
}
export const hoy = () => aInput(new Date())

export function agregarDiasHabiles(fechaIngreso, cantidad) {
  const [anio, mes, dia] = fechaInput(fechaIngreso).split('-').map(Number)
  const resultado = new Date(anio, mes - 1, dia)
  let agregados = 0
  while (agregados < cantidad) {
    resultado.setDate(resultado.getDate() + 1)
    if (resultado.getDay() !== 0 && resultado.getDay() !== 6) agregados++
  }
  return aInput(resultado)
}
