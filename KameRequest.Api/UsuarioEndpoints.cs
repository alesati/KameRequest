using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services.Abstract;
using KameRequest.Services;

namespace KameRequest.Api;

// Define las operaciones para administrar las cuentas del sistema.
public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/usuarios").WithTags("Usuarios").RequireAuthorization();

        grupo.MapGet("/", (IUsuarioService servicio, int pagina = 1, int tamano = 10) =>
        {
            var datos = servicio.ListarUsuarios(pagina, tamano).Select(u => new
            {
                u.IdUsuario, u.NombreCompleto, u.NombreUsuario, u.Correo, u.TipoUsuario, u.Estado
            }).ToList();
            return Results.Ok(new { datos, pagina, tamano, total = servicio.ContarUsuarios() });
        });

        grupo.MapGet("/{id:int}", (int id, IUsuarioService servicio) =>
        {
            var usuario = servicio.ObtenerUsuario(id);
            return usuario is null ? Results.NotFound() : Results.Ok(Respuesta(usuario));
        });

        grupo.MapPost("/", (UsuarioFormulario nuevo, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            nuevo.IdUsuario = 0;
            if (!operaciones.CrearUsuario(usuario, nuevo, out var error))
                return error == UsuarioService.ErrorDuplicado ? Results.Conflict(new { mensaje = error }) : Results.BadRequest(new { mensaje = error });
            var respuesta = Respuesta(nuevo);
            return Results.Created($"/api/usuarios/{nuevo.IdUsuario}", respuesta);
        });

        grupo.MapPut("/{id:int}", (int id, UsuarioFormulario actual, IUsuarioService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            actual.IdUsuario = id;
            if (!operaciones.ActualizarUsuario(usuario, anterior, actual, out var error))
                return error == UsuarioService.ErrorDuplicado ? Results.Conflict(new { mensaje = error }) : Results.BadRequest(new { mensaje = error });
            var respuesta = Respuesta(actual);
            return Results.Ok(respuesta);
        });

        grupo.MapPut("/{id:int}/estado", (int id, Usuario datos, IUsuarioService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            if (!int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuarioActual))
                return Results.Unauthorized();
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            if (!operaciones.CambiarEstadoUsuario(usuario, anterior, datos.Estado, idUsuarioActual, out var actual, out var error))
                return Results.BadRequest(new { mensaje = error });
            return Results.Ok(actual is null ? null : Respuesta(actual));
        });

        grupo.MapDelete("/{id:int}", (int id, IUsuarioService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            if (!int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var idUsuarioActual))
                return Results.Unauthorized();
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            if (!operaciones.EliminarUsuario(usuario, anterior, idUsuarioActual, out var error))
                return error == UsuarioService.ErrorAutoEliminacion
                    ? Results.BadRequest(new { mensaje = error }) : Results.Conflict(new { mensaje = error });
            return Results.NoContent();
        });
    }

    // La respuesta y la bitacora no contienen contraseñas.
    private static object Respuesta(UsuarioFormulario usuario) => new
    {
        usuario.IdUsuario, usuario.NombreCompleto, usuario.NombreUsuario,
        usuario.Correo, usuario.TipoUsuario, usuario.Estado
    };
}

