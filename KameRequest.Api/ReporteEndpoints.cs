using System.Security.Claims;
using KameRequest.Services;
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
            IReporteService reportes, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario, int? pagina, int? tamano) =>
        {
            if (pagina.HasValue || tamano.HasValue)
            {
                var numeroPagina = pagina ?? 1;
                var cantidadPagina = tamano ?? 10;
                var resultado = operaciones.ReporteTareasUsuarioPaginado(usuario, nombreUsuario, mes, anio, numeroPagina, cantidadPagina);
                return Results.Ok(new { datos = resultado.Datos, pagina = numeroPagina, tamano = cantidadPagina, cantidad = resultado.Cantidad, totalHoras = resultado.TotalHoras });
            }
            var datos = operaciones.ReporteTareasUsuario(usuario, nombreUsuario, mes, anio);
            return Results.Ok(new { datos, totalHoras = reportes.TotalHoras(datos) });
        });

        grupo.MapGet("/tareas-por-solicitud", (int idSolicitud, int mes, int anio,
            IReporteService reportes, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var (solicitud, datos) = operaciones.ReporteTareasSolicitud(usuario, idSolicitud, mes, anio);
            return Results.Ok(new
            {
                solicitud = new { solicitud.IdSolicitud, solicitud.ConsecutivoOficio, solicitud.Titulo },
                datos,
                totalHoras = reportes.TotalHoras(datos)
            });
        });

        // Los totales corresponden a todo el mes, no solo a la pagina consultada.
        grupo.MapGet("/facturacion-mensual", (int mes, int anio,
            IReporteService reportes, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario, int pagina = 1, int tamano = 10) =>
        {
            var (datos, cantidad, totales) = operaciones.ReporteFacturacion(usuario, mes, anio, pagina, tamano);
            return Results.Ok(new
            {
                datos, pagina, tamano, cantidad,
                totales = new { subtotal = totales.Monto, iva = totales.Iva, total = totales.Total }
            });
        });
    }

}

