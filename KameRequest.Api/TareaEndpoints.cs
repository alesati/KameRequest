using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Administra las tareas de la solicitud indicada en la ruta.
public static class TareaEndpoints
{
    public static void MapTareaEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/solicitudes/{idSolicitud:int}/tareas")
            .WithTags("Tareas").RequireAuthorization();

        grupo.MapGet("/", (int idSolicitud, ITareaService servicio, int pagina = 1, int tamano = 10) =>
        {
            return Results.Ok(new { datos = servicio.ObtenerPaginaPorSolicitud(idSolicitud, pagina, tamano), pagina, tamano, total = servicio.ContarPorSolicitud(idSolicitud) });
        });

        grupo.MapGet("/{id:int}", (int idSolicitud, int id, ITareaService servicio) =>
        {
            var tarea = servicio.ObtenerDeSolicitud(idSolicitud, id);
            return tarea is null ? Results.NotFound() : Results.Ok(tarea);
        });

        grupo.MapPost("/", (int idSolicitud, DatosTarea datos, ITareaService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            // La tarea se asigna al usuario de la sesion, no a un ID enviado por el cliente.
            if (!int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario))
                return Results.Unauthorized();
            var tarea = datos.AModelo();
            try
            {
                tarea = operaciones.CrearTarea(usuario, idSolicitud, idUsuario, tarea);
            }
            catch (RecursoNoEncontradoException)
            {
                return Results.NotFound();
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
            var creada = tarea;
            return Results.Created($"/api/solicitudes/{idSolicitud}/tareas/{tarea.IdTarea}", creada);
        });

        grupo.MapPut("/{id:int}", (int idSolicitud, int id, DatosTarea datos, ITareaService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var tarea = datos.AModelo();
            tarea.IdTarea = id;
            try
            {
                var actualizada = operaciones.ActualizarTarea(usuario, idSolicitud, tarea);
                return Results.Ok(actualizada);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
        });

        grupo.MapDelete("/{id:int}", (int idSolicitud, int id, ITareaService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminada = operaciones.EliminarTarea(usuario, idSolicitud, id);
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

// Datos que el cliente puede enviar para crear o editar una tarea.
public class DatosTarea
{
    public string Descripcion { get; set; } = string.Empty;
    public DateTime? Fecha { get; set; }
    public decimal HorasInvertidas { get; set; }

    public TareaSolicitud AModelo() => new()
    {
        Descripcion = Descripcion, Fecha = Fecha ?? default, HorasInvertidas = HorasInvertidas
    };
}
