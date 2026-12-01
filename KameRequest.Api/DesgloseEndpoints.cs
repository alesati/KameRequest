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

        grupo.MapPost("/", (int idSolicitud, DesgloseSolicitud desglose, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            desglose.IdDesglose = 0;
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

        grupo.MapPut("/{id:int}", (int idSolicitud, int id, DesgloseSolicitud desglose, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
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

