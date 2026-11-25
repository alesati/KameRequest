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
            if (pagina < 1 || tamano is < 1 or > 10 || (long)(pagina - 1) * tamano > int.MaxValue)
                return Results.BadRequest(new { mensaje = "Indique una pagina valida y un tamaño entre 1 y 10." });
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

        grupo.MapPost("/", (DatosUsuario datos, IUsuarioService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var nuevo = datos.AModelo();
            nuevo.Estado = "Activo";
            if (!servicio.CrearUsuario(nuevo, out var error))
                return error == UsuarioService.ErrorDuplicado ? Results.Conflict(new { mensaje = error }) : Results.BadRequest(new { mensaje = error });
            var respuesta = Respuesta(nuevo);
            bitacora.RegistrarCreacion(usuario, "usuario", respuesta);
            return Results.Created($"/api/usuarios/{nuevo.IdUsuario}", respuesta);
        });

        grupo.MapPut("/{id:int}", (int id, DatosUsuario datos, IUsuarioService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            var actual = datos.AModelo();
            actual.IdUsuario = id;
            actual.Estado = anterior.Estado;
            actual.TipoUsuario = anterior.TipoUsuario;
            if (!servicio.ActualizarUsuario(actual, out var error))
                return error == UsuarioService.ErrorDuplicado ? Results.Conflict(new { mensaje = error }) : Results.BadRequest(new { mensaje = error });
            var respuesta = Respuesta(actual);
            bitacora.RegistrarActualizacion(usuario, "usuario", Respuesta(anterior), respuesta);
            return Results.Ok(respuesta);
        });

        grupo.MapPut("/{id:int}/estado", (int id, DatosEstadoUsuario datos, IUsuarioService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            if (usuario.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString() && datos.Estado != "Activo")
                return Results.BadRequest(new { mensaje = "No puede desactivar su propia cuenta." });
            if (!servicio.CambiarEstadoUsuario(id, datos.Estado, out var error))
                return Results.BadRequest(new { mensaje = error });
            var actual = servicio.ObtenerUsuario(id);
            bitacora.RegistrarActualizacion(usuario, "estado de usuario", Respuesta(anterior), actual is null ? null : Respuesta(actual));
            return Results.Ok(actual is null ? null : Respuesta(actual));
        });

        // No permite eliminar la cuenta con la que se inicio sesion.
        grupo.MapDelete("/{id:int}", (int id, IUsuarioService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            if (usuario.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
                return Results.BadRequest(new { mensaje = "No puede eliminar el usuario con el que inicio sesion." });
            var anterior = servicio.ObtenerUsuario(id);
            if (anterior is null) return Results.NotFound();
            if (!servicio.EliminarUsuario(id, out var error))
                return Results.Conflict(new { mensaje = error });
            bitacora.RegistrarEliminacion(usuario, "usuario", Respuesta(anterior));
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

// Datos recibidos al crear o editar una cuenta.
public class DatosUsuario
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Contrasena { get; set; }

    public UsuarioFormulario AModelo() => new()
    {
        NombreCompleto = NombreCompleto, NombreUsuario = NombreUsuario,
        Correo = Correo, Contrasena = Contrasena
    };
}

// Estado solicitado para una cuenta existente.
public class DatosEstadoUsuario
{
    public string Estado { get; set; } = string.Empty;
}
