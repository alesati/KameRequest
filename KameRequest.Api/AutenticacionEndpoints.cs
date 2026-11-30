using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services;
using KameRequest.Services.Abstract;
using Microsoft.IdentityModel.Tokens;

namespace KameRequest.Api;

// Recibe las credenciales y entrega el token para las rutas protegidas.
public static class AutenticacionEndpoints
{
    public static void MapAutenticacionEndpoints(this IEndpointRouteBuilder routes)
    {
        var grupo = routes.MapGroup("/api/autenticacion").WithTags("Autenticacion");
        grupo.MapPost("/sesion", (InicioSesion datos, IUsuarioService usuarios, IBitacoraService bitacora, IConfiguration configuracion, HttpContext contexto) =>
        {
            if (string.IsNullOrWhiteSpace(datos.NombreUsuario) || string.IsNullOrWhiteSpace(datos.Contrasena))
                return Results.BadRequest(new { mensaje = "Digite el usuario y la contraseña." });
            var resultado = usuarios.ValidarAcceso(datos, out var usuario);
            if (resultado != ResultadoAcceso.Correcto || usuario is null)
            {
                bitacora.RegistrarSistema($"Intento fallido de inicio de sesion. Resultado: {resultado}");
                var mensaje = resultado switch
                {
                    ResultadoAcceso.UsuarioBloqueado => "El usuario se encuentra bloqueado.",
                    ResultadoAcceso.UsuarioInactivo => "El usuario se encuentra inactivo.",
                    _ => "Usuario y/o contraseña incorrectos."
                };
                return Results.Json(new { mensaje }, statusCode: StatusCodes.Status401Unauthorized);
            }

            bitacora.Registrar(usuario.IdUsuario, "Inicio de sesion exitoso.");

            // El token contiene solo los datos necesarios para identificar al usuario.
            var expiracion = DateTime.UtcNow.AddMonths(1);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                new Claim(ClaimTypes.Role, usuario.TipoUsuario)
            };
            var credenciales = new SigningCredentials(ConfiguracionJwt.ObtenerClave(configuracion), SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(ConfiguracionJwt.Emisor, ConfiguracionJwt.Audiencia,
                claims, expires: expiracion, signingCredentials: credenciales);
            contexto.Response.Headers.CacheControl = "no-store";
            return Results.Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expira = expiracion,
                usuario = new { usuario.IdUsuario, usuario.NombreCompleto, usuario.TipoUsuario }
            });
        }).AllowAnonymous();

        // Devuelve los datos de la sesion validada.
        grupo.MapGet("/sesion", (ClaimsPrincipal usuario) => Results.Ok(new
        {
            idUsuario = usuario.FindFirstValue(ClaimTypes.NameIdentifier),
            nombreCompleto = usuario.Identity?.Name,
            tipoUsuario = usuario.FindFirstValue(ClaimTypes.Role)
        }));
    }
}
