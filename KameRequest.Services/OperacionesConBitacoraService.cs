using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services.Abstract;

namespace KameRequest.Services;

// Coordina las operaciones y registra sus resultados en la bitacora.
public class OperacionesConBitacoraService(
    ISolicitudService solicitudes,
    ITareaService tareas,
    IDesgloseService desgloses,
    IRepresentanteService representantes,
    IEstadoService estados,
    IUsuarioService usuarios,
    IReporteService reportes,
    IBitacoraService bitacora)
{
    public ResultadoAcceso IniciarSesion(InicioSesion datos, out Usuario? usuario)
    {
        var resultado = usuarios.ValidarAcceso(datos, out usuario);
        if (resultado == ResultadoAcceso.Correcto && usuario is not null)
            bitacora.Registrar(usuario.IdUsuario, "Inicio de sesion exitoso.");
        else if (resultado != ResultadoAcceso.DatosIncompletos)
            bitacora.RegistrarSistema($"Intento fallido de inicio de sesion. Resultado: {resultado}");
        return resultado;
    }

    public Solicitud CrearSolicitud(ClaimsPrincipal usuario, Solicitud solicitud)
    {
        solicitud.IdSolicitud = solicitudes.Crear(solicitud);
        var creada = solicitudes.Obtener(solicitud.IdSolicitud) ?? solicitud;
        bitacora.RegistrarCreacion(usuario, "solicitud", creada);
        return creada;
    }

    public Solicitud ActualizarSolicitud(ClaimsPrincipal usuario, Solicitud solicitud)
    {
        var cambio = solicitudes.ActualizarConNotificacion(usuario, solicitud);
        bitacora.RegistrarActualizacion(usuario, "solicitud", cambio.Anterior, cambio.Actual);
        return cambio.Actual;
    }

    public Solicitud? EliminarSolicitud(ClaimsPrincipal usuario, int id)
    {
        var eliminado = solicitudes.EliminarSeguro(id);
        if (eliminado is not null) bitacora.RegistrarEliminacion(usuario, "solicitud", eliminado);
        return eliminado;
    }

    public TareaSolicitud CrearTarea(ClaimsPrincipal usuario, int idSolicitud, int idUsuario, TareaSolicitud tarea)
    {
        tarea.IdTarea = tareas.CrearParaSolicitud(idSolicitud, idUsuario, tarea);
        var creada = tareas.Obtener(tarea.IdTarea) ?? tarea;
        bitacora.RegistrarCreacion(usuario, "tarea", creada);
        return creada;
    }

    public TareaSolicitud? ActualizarTarea(ClaimsPrincipal usuario, int idSolicitud, TareaSolicitud tarea)
    {
        var anterior = tareas.ActualizarParaSolicitud(idSolicitud, tarea);
        var actual = tareas.Obtener(tarea.IdTarea);
        bitacora.RegistrarActualizacion(usuario, "tarea", anterior, actual);
        return actual;
    }

    public TareaSolicitud? EliminarTarea(ClaimsPrincipal usuario, int idSolicitud, int id)
    {
        var eliminado = tareas.EliminarDeSolicitud(idSolicitud, id);
        if (eliminado is not null) bitacora.RegistrarEliminacion(usuario, "tarea", eliminado);
        return eliminado;
    }

    public DesgloseSolicitud CrearDesglose(ClaimsPrincipal usuario, int idSolicitud, DesgloseSolicitud desglose)
    {
        desglose.IdDesglose = desgloses.CrearParaSolicitud(idSolicitud, desglose);
        var creado = desgloses.Obtener(desglose.IdDesglose) ?? desglose;
        bitacora.RegistrarCreacion(usuario, "desglose", creado);
        return creado;
    }

    public DesgloseSolicitud? ActualizarDesglose(ClaimsPrincipal usuario, int idSolicitud, DesgloseSolicitud desglose)
    {
        var anterior = desgloses.ActualizarParaSolicitud(idSolicitud, desglose);
        var actual = desgloses.Obtener(desglose.IdDesglose);
        bitacora.RegistrarActualizacion(usuario, "desglose", anterior, actual);
        return actual;
    }

    public DesgloseSolicitud? EliminarDesglose(ClaimsPrincipal usuario, int idSolicitud, int id)
    {
        var eliminado = desgloses.EliminarDeSolicitud(idSolicitud, id);
        if (eliminado is not null) bitacora.RegistrarEliminacion(usuario, "desglose", eliminado);
        return eliminado;
    }

    public void CrearRepresentante(ClaimsPrincipal usuario, Representante dato)
    {
        dato.IdRepresentante = representantes.Crear(dato);
        bitacora.RegistrarCreacion(usuario, "representante", dato);
    }

    public void ActualizarRepresentante(ClaimsPrincipal usuario, Representante anterior, Representante actual)
    {
        representantes.Actualizar(actual);
        bitacora.RegistrarActualizacion(usuario, "representante", anterior, actual);
    }

    public Representante? EliminarRepresentante(ClaimsPrincipal usuario, int id)
    {
        var eliminado = representantes.EliminarSeguro(id);
        if (eliminado is not null) bitacora.RegistrarEliminacion(usuario, "representante", eliminado);
        return eliminado;
    }

    public void CrearEstado(ClaimsPrincipal usuario, Estado dato)
    {
        dato.idEstado = estados.Crear(dato);
        bitacora.RegistrarCreacion(usuario, "estado", dato);
    }

    public void ActualizarEstado(ClaimsPrincipal usuario, Estado anterior, Estado actual)
    {
        estados.Actualizar(actual);
        bitacora.RegistrarActualizacion(usuario, "estado", anterior, actual);
    }

    public Estado? EliminarEstado(ClaimsPrincipal usuario, int id)
    {
        var eliminado = estados.EliminarSeguro(id);
        if (eliminado is not null) bitacora.RegistrarEliminacion(usuario, "estado", eliminado);
        return eliminado;
    }

    // La bitacora nunca recibe la contraseña del formulario.
    private static object DatosUsuario(UsuarioFormulario dato) => new
    {
        dato.IdUsuario, dato.NombreCompleto, dato.NombreUsuario, dato.Correo, dato.TipoUsuario, dato.Estado
    };

    public bool CrearUsuario(ClaimsPrincipal usuario, UsuarioFormulario dato, out string? error)
    {
        if (!usuarios.CrearUsuario(dato, out error)) return false;
        bitacora.RegistrarCreacion(usuario, "usuario", DatosUsuario(dato));
        return true;
    }

    public bool ActualizarUsuario(ClaimsPrincipal usuario, UsuarioFormulario anterior, UsuarioFormulario actual, out string? error)
    {
        if (!usuarios.ActualizarUsuario(actual, out error)) return false;
        bitacora.RegistrarActualizacion(usuario, "usuario", DatosUsuario(anterior), DatosUsuario(actual));
        return true;
    }

    public bool CambiarEstadoUsuario(ClaimsPrincipal usuario, UsuarioFormulario anterior, string estado, int idUsuarioActual, out UsuarioFormulario? actual, out string? error)
    {
        actual = null;
        if (!usuarios.CambiarEstadoUsuario(anterior.IdUsuario, estado, idUsuarioActual, out error)) return false;
        actual = usuarios.ObtenerUsuario(anterior.IdUsuario);
        bitacora.RegistrarActualizacion(usuario, "estado de usuario", DatosUsuario(anterior), actual is null ? null : DatosUsuario(actual));
        return true;
    }

    public bool EliminarUsuario(ClaimsPrincipal usuario, UsuarioFormulario anterior, int idUsuarioActual, out string? error)
    {
        if (!usuarios.EliminarUsuario(anterior.IdUsuario, idUsuarioActual, out error)) return false;
        bitacora.RegistrarEliminacion(usuario, "usuario", DatosUsuario(anterior));
        return true;
    }

    public IReadOnlyList<TareaReporteDto> ReporteTareasUsuario(ClaimsPrincipal usuario, string nombre, int mes, int anio)
    {
        var datos = reportes.TareasPorUsuario(nombre, mes, anio);
        bitacora.RegistrarConsulta(usuario, "reporte de tareas por usuario");
        return datos;
    }

    public (IReadOnlyList<TareaReporteDto> Datos, int Cantidad, decimal TotalHoras) ReporteTareasUsuarioPaginado(ClaimsPrincipal usuario, string nombre, int mes, int anio, int pagina, int tamano)
    {
        var resultado = reportes.TareasPorUsuarioPaginadas(nombre, mes, anio, pagina, tamano);
        bitacora.RegistrarConsulta(usuario, "reporte de tareas por usuario");
        return resultado;
    }

    public (Solicitud Solicitud, IReadOnlyList<TareaReporteDto> Datos) ReporteTareasSolicitud(ClaimsPrincipal usuario, int id, int mes, int anio)
    {
        var resultado = reportes.ReportePorSolicitud(id, mes, anio);
        bitacora.RegistrarConsulta(usuario, "reporte de tareas por solicitud");
        return resultado;
    }

    public (IReadOnlyList<Rpt_FacturacionMes> Datos, int Cantidad, Rpt_FacturacionMes Totales) ReporteFacturacion(ClaimsPrincipal usuario, int mes, int anio, int pagina, int tamano)
    {
        var datos = reportes.FacturacionPorMes(mes, anio, pagina, tamano);
        var cantidad = reportes.ContarFacturacionPorMes(mes, anio);
        var totales = reportes.TotalesFacturacionPorMes(mes, anio);
        bitacora.RegistrarConsulta(usuario, "reporte de facturacion mensual");
        return (datos, cantidad, totales);
    }
}

