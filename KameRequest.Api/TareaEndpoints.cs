using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Administra las tareas de la solicitud indicada en la ruta.
public static class TareaEndpoints
{
    public static void MapTareaEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/solicitudes/{idSolicitud:int}/tareas")
            .WithTags("Tareas").RequireAuthorization();

        grupo.MapGet("/", (int idSolicitud, ISolicitudService solicitudes, ITareaService servicio, int pagina = 1, int tamano = 10) =>
        {
            if (pagina < 1 || tamano is < 1 or > 10 || (long)(pagina - 1) * tamano > int.MaxValue)
                return Results.BadRequest(new { mensaje = "Indique una pagina valida y un tamaño entre 1 y 10." });
            if (solicitudes.Obtener(idSolicitud) is null)
                return Results.NotFound();
            return Results.Ok(new { datos = servicio.ObtenerPaginaPorSolicitud(idSolicitud, pagina, tamano), pagina, tamano, total = servicio.ContarPorSolicitud(idSolicitud) });
        });

        grupo.MapGet("/{id:int}", (int idSolicitud, int id, ITareaService servicio) =>
        {
            var tarea = servicio.Obtener(id);
            return tarea is null || tarea.IdSolicitud != idSolicitud ? Results.NotFound() : Results.Ok(tarea);
        });

        grupo.MapPost("/", (int idSolicitud, DatosTarea datos, ISolicitudService solicitudes, ITareaService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            if (solicitudes.Obtener(idSolicitud) is null)
                return Results.NotFound();
            // La tarea se asigna al usuario de la sesion, no a un ID enviado por el cliente.
            if (!int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuario))
                return Results.Unauthorized();
            var tarea = datos.AModelo();
            tarea.IdSolicitud = idSolicitud;
            tarea.IdUsuario = idUsuario;
            try
            {
                tarea.IdTarea = servicio.CrearParaSolicitud(tarea);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
            var creada = servicio.Obtener(tarea.IdTarea) ?? tarea;
            bitacora.RegistrarCreacion(usuario, "tarea", creada);
            return Results.Created($"/api/solicitudes/{idSolicitud}/tareas/{tarea.IdTarea}", creada);
        });

        grupo.MapPut("/{id:int}", (int idSolicitud, int id, DatosTarea datos, ITareaService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var actual = servicio.Obtener(id);
            if (actual is null || actual.IdSolicitud != idSolicitud)
                return Results.NotFound();
            var tarea = datos.AModelo();
            tarea.IdTarea = id;
            try
            {
                var anterior = servicio.ActualizarParaSolicitud(idSolicitud, tarea);
                var actualizada = servicio.Obtener(id);
                bitacora.RegistrarActualizacion(usuario, "tarea", anterior, actualizada);
                return Results.Ok(actualizada);
            }
            catch (ArgumentException error)
            {
                return Results.BadRequest(new { mensaje = error.Message });
            }
        });

        grupo.MapDelete("/{id:int}", (int idSolicitud, int id, ITareaService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminada = servicio.EliminarDeSolicitud(idSolicitud, id);
                if (eliminada is null)
                    return Results.NotFound();
                bitacora.RegistrarEliminacion(usuario, "tarea", eliminada);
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
