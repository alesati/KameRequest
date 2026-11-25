using System.Security.Claims;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Expone los reportes y sus filtros para la interfaz.
public static class ReporteEndpoints
{
    public static void MapReporteEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/reportes").WithTags("Reportes").RequireAuthorization();

        // Opciones para los filtros de los reportes de tareas.
        grupo.MapGet("/usuarios-con-tareas", (IReporteService reportes) =>
            Results.Ok(reportes.ListarUsuariosConTareas()));

        grupo.MapGet("/solicitudes", (ISolicitudService solicitudes) =>
            Results.Ok(solicitudes.ListarParaReporte().Select(solicitud => new
            {
                solicitud.IdSolicitud,
                solicitud.ConsecutivoOficio,
                solicitud.Titulo
            })));

        grupo.MapGet("/tareas-por-usuario", (string nombreUsuario, int mes, int anio,
            IReporteService reportes, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || !PeriodoValido(mes, anio))
                return Results.BadRequest(new { mensaje = "Indique el usuario y un periodo valido." });
            var datos = reportes.TareasPorUsuario(nombreUsuario, mes, anio);
            bitacora.RegistrarConsulta(usuario, "reporte de tareas por usuario");
            return Results.Ok(new { datos, totalHoras = datos.Sum(tarea => tarea.HorasInvertidas) });
        });

        grupo.MapGet("/tareas-por-solicitud", (int idSolicitud, int mes, int anio,
            ISolicitudService solicitudes, IReporteService reportes, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            if (idSolicitud <= 0 || !PeriodoValido(mes, anio))
                return Results.BadRequest(new { mensaje = "Indique la solicitud y un periodo valido." });
            var solicitud = solicitudes.Obtener(idSolicitud);
            if (solicitud is null)
                return Results.NotFound();
            var datos = reportes.TareasPorSolicitud(idSolicitud, mes, anio);
            bitacora.RegistrarConsulta(usuario, "reporte de tareas por solicitud");
            return Results.Ok(new
            {
                solicitud = new { solicitud.IdSolicitud, solicitud.ConsecutivoOficio, solicitud.Titulo },
                datos,
                totalHoras = datos.Sum(tarea => tarea.HorasInvertidas)
            });
        });

        // Los totales corresponden a todo el mes, no solo a la pagina consultada.
        grupo.MapGet("/facturacion-mensual", (int mes, int anio,
            IReporteService reportes, IBitacoraService bitacora, ClaimsPrincipal usuario, int pagina = 1, int tamano = 10) =>
        {
            if (!PeriodoValido(mes, anio) || pagina < 1 || tamano is < 1 or > 10 || (long)(pagina - 1) * tamano > int.MaxValue)
                return Results.BadRequest(new { mensaje = "Indique un periodo y una paginacion validos." });
            var datos = reportes.FacturacionPorMes(mes, anio, pagina, tamano);
            var cantidad = reportes.ContarFacturacionPorMes(mes, anio);
            var totales = reportes.TotalesFacturacionPorMes(mes, anio);
            bitacora.RegistrarConsulta(usuario, "reporte de facturacion mensual");
            return Results.Ok(new
            {
                datos, pagina, tamano, cantidad,
                totales = new { subtotal = totales.Monto, iva = totales.Iva, total = totales.Total }
            });
        });
    }

    private static bool PeriodoValido(int mes, int anio) => mes is >= 1 and <= 12 && anio is >= 1000 and <= 9999;
}
