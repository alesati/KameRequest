using KameRequest.Models;
using KameRequest.Services.Abstract;
using System.Security.Claims;
using KameRequest.Services;

namespace KameRequest.Api;

// Define las operaciones HTTP para administrar solicitudes.
public static class SolicitudEndpoints
{
    public static void MapSolicitudEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/solicitudes")
            .WithTags("Solicitudes")
            .RequireAuthorization();

        grupo.MapGet("/", (ISolicitudService servicio, int pagina = 1, int tamano = 5) =>
        {

            var datos = servicio.ObtenerPagina(pagina, tamano).Select(RespuestaSolicitud.DesdeModelo);
            var total = servicio.Contar();
            return Results.Ok(new { datos, pagina, tamano, total });
        });

        grupo.MapGet("/{id:int}", (int id, ISolicitudService servicio) =>
        {
            var solicitud = servicio.Obtener(id);
            return solicitud is null ? Results.NotFound() : Results.Ok(RespuestaSolicitud.DesdeModelo(solicitud));
        });

        // El servicio valida y guarda; la respuesta incluye la ruta del registro creado.
        grupo.MapPost("/", (Solicitud solicitud, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            solicitud.IdSolicitud = 0;
            try
            {
                solicitud = operaciones.CrearSolicitud(usuario, solicitud);
            }
            catch (RegistroDuplicadoException error)
            {
                return Results.Conflict(new { mensaje = error.Message });
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }

            var creada = solicitud;
            return Results.Created($"/api/solicitudes/{solicitud.IdSolicitud}", RespuestaSolicitud.DesdeModelo(creada));
        });

        grupo.MapPut("/{id:int}", (int id, Solicitud solicitud, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            solicitud.IdSolicitud = id;
            try
            {
                var actual = operaciones.ActualizarSolicitud(usuario, solicitud);
                return Results.Ok(RespuestaSolicitud.DesdeModelo(actual));
            }
            catch (RegistroDuplicadoException error)
            {
                return Results.Conflict(new { mensaje = error.Message });
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
        });

        grupo.MapDelete("/{id:int}", (int id, ISolicitudService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminada = operaciones.EliminarSolicitud(usuario, id);
                if (eliminada is null)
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

// Datos de la solicitud usados por la interfaz principal.
public record RespuestaSolicitud(
    int IdSolicitud, string ConsecutivoOficio, string Titulo, string? Descripcion,
    int? IdRepresentante, string? Representante, string? Observaciones, int IdEstado,
    string Estado, DateTime FechaIngreso, DateTime? FechaRespuesta, DateTime? FechaInicio,
    string? DocumentoRespuesta, string? DocumentoInicio)
{
    public static RespuestaSolicitud DesdeModelo(Solicitud solicitud) => new(
        solicitud.IdSolicitud, solicitud.ConsecutivoOficio, solicitud.Titulo, solicitud.Descripcion,
        solicitud.IdRepresentante, solicitud.Representante, solicitud.Observaciones, solicitud.IdEstado,
        solicitud.Estado, solicitud.FechaIngreso, solicitud.FechaRespuesta, solicitud.FechaInicio,
        solicitud.DocumentoRespuesta, solicitud.DocumentoInicio);
}
