using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Administra los desgloses de la solicitud indicada en la ruta.
public static class DesgloseEndpoints
{
    public static void MapDesgloseEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/solicitudes/{idSolicitud:int}/desgloses")
            .WithTags("Desgloses").RequireAuthorization();

        grupo.MapGet("/", (int idSolicitud, ISolicitudService solicitudes, IDesgloseService servicio, int pagina = 1, int tamano = 10) =>
        {
            if (pagina < 1 || tamano is < 1 or > 10 || (long)(pagina - 1) * tamano > int.MaxValue)
                return Results.BadRequest(new { mensaje = "Indique una pagina valida y un tamaño entre 1 y 10." });
            if (solicitudes.Obtener(idSolicitud) is null)
                return Results.NotFound();
            return Results.Ok(new { datos = servicio.ObtenerPaginaPorSolicitud(idSolicitud, pagina, tamano), pagina, tamano, total = servicio.ContarPorSolicitud(idSolicitud) });
        });

        grupo.MapGet("/{id:int}", (int idSolicitud, int id, IDesgloseService servicio) =>
        {
            var desglose = servicio.Obtener(id);
            return desglose is null || desglose.IdSolicitud != idSolicitud ? Results.NotFound() : Results.Ok(desglose);
        });

        grupo.MapPost("/", (int idSolicitud, DatosDesglose datos, ISolicitudService solicitudes, IDesgloseService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            if (solicitudes.Obtener(idSolicitud) is null)
                return Results.NotFound();
            var desglose = datos.AModelo();
            try
            {
                desglose.IdDesglose = servicio.CrearParaSolicitud(idSolicitud, desglose);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
            var creado = servicio.Obtener(desglose.IdDesglose) ?? desglose;
            bitacora.RegistrarCreacion(usuario, "desglose", creado);
            return Results.Created($"/api/solicitudes/{idSolicitud}/desgloses/{desglose.IdDesglose}", creado);
        });

        grupo.MapPut("/{id:int}", (int idSolicitud, int id, DatosDesglose datos, IDesgloseService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var actual = servicio.Obtener(id);
            if (actual is null || actual.IdSolicitud != idSolicitud)
                return Results.NotFound();
            var desglose = datos.AModelo();
            desglose.IdDesglose = id;
            try
            {
                var anterior = servicio.ActualizarParaSolicitud(idSolicitud, desglose);
                var actualizado = servicio.Obtener(id);
                bitacora.RegistrarActualizacion(usuario, "desglose", anterior, actualizado);
                return Results.Ok(actualizado);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
        });

        grupo.MapDelete("/{id:int}", (int idSolicitud, int id, IDesgloseService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = servicio.EliminarDeSolicitud(idSolicitud, id);
                if (eliminado is null)
                    return Results.NotFound();
                bitacora.RegistrarEliminacion(usuario, "desglose", eliminado);
                return Results.NoContent();
            }
            catch (InvalidOperationException error)
            {
                return Results.Conflict(new { mensaje = error.Message });
            }
        });
    }
}

// Datos que el cliente puede enviar para crear o editar un desglose.
public class DatosDesglose
{
    public int Mes { get; set; }
    public int Anio { get; set; }
    public decimal Horas { get; set; }
    public decimal Monto { get; set; }
    public decimal PorcentajeCobro { get; set; }
    public string? Observaciones { get; set; }

    public DesgloseSolicitud AModelo() => new()
    {
        Mes = Mes, Anio = Anio, Horas = Horas, Monto = Monto,
        PorcentajeCobro = PorcentajeCobro, Observaciones = Observaciones
    };
}
