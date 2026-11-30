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
        grupo.MapPost("/sesion", (InicioSesion datos, IUsuarioService usuarios, OperacionesConBitacoraService operaciones, IConfiguration configuracion, HttpContext contexto) =>
        {
            var resultado = operaciones.IniciarSesion(datos, out var usuario);
            if (resultado == ResultadoAcceso.DatosIncompletos)
                return Results.BadRequest(new { mensaje = usuarios.MensajeAcceso(resultado) });
            if (resultado != ResultadoAcceso.Correcto || usuario is null)
            {
                return Results.Json(new { mensaje = usuarios.MensajeAcceso(resultado) }, statusCode: StatusCodes.Status401Unauthorized);
            }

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
