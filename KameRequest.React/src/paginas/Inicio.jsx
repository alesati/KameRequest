export default function Inicio({ sesion }) {
  return (
    <section className="bienvenida text-center">
      <img src="/img/logo-kamerequest.png" className="logo-bienvenida" alt="Logo de KameRequest" />
      <h1>Bienvenido, {sesion.usuario.nombreCompleto}</h1>
    </section>
  )
}
