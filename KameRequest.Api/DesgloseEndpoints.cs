using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Administra los desgloses de la solicitud indicada en la ruta.
public static class DesgloseEndpoints
{
    public static void MapDesgloseEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/solicitudes/{idSolicitud:int}/desgloses")
            .WithTags("Desgloses").RequireAuthorization();

        grupo.MapGet("/", (int idSolicitud, IDesgloseService servicio, int pagina = 1, int tamano = 10) =>
        {
            return Results.Ok(new { datos = servicio.ObtenerPaginaPorSolicitud(idSolicitud, pagina, tamano), pagina, tamano, total = servicio.ContarPorSolicitud(idSolicitud) });
        });

        grupo.MapGet("/{id:int}", (int idSolicitud, int id, IDesgloseService servicio) =>
        {
            var desglose = servicio.ObtenerDeSolicitud(idSolicitud, id);
            return desglose is null ? Results.NotFound() : Results.Ok(desglose);
        });

        grupo.MapPost("/", (int idSolicitud, DatosDesglose datos, IDesgloseService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var desglose = datos.AModelo();
            try
            {
                desglose = operaciones.CrearDesglose(usuario, idSolicitud, desglose);
            }
            catch (RecursoNoEncontradoException)
            {
                return Results.NotFound();
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
            var creado = desglose;
            return Results.Created($"/api/solicitudes/{idSolicitud}/desgloses/{desglose.IdDesglose}", creado);
        });

        grupo.MapPut("/{id:int}", (int idSolicitud, int id, DatosDesglose datos, IDesgloseService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var desglose = datos.AModelo();
            desglose.IdDesglose = id;
            try
            {
                var actualizado = operaciones.ActualizarDesglose(usuario, idSolicitud, desglose);
                return Results.Ok(actualizado);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
        });

        grupo.MapDelete("/{id:int}", (int idSolicitud, int id, IDesgloseService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = operaciones.EliminarDesglose(usuario, idSolicitud, id);
                if (eliminado is null)
                    return Results.NotFound();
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
