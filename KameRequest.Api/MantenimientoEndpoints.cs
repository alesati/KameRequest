using System.Security.Claims;
using KameRequest.Models;
using KameRequest.Services.Abstract;
using KameRequest.Services;

namespace KameRequest.Api;

// Define las operaciones de representantes y estados de solicitud.
public static class MantenimientoEndpoints
{
    public static void MapMantenimientoEndpoints(this IEndpointRouteBuilder routes)
    {
        var representantes = routes.MapGroup("/api/representantes").WithTags("Representantes").RequireAuthorization();
        representantes.MapGet("/pagina", (IRepresentanteService servicio, int pagina = 1, int tamano = 10) =>
        {
            return Results.Ok(new { datos = servicio.ObtenerPagina(pagina, tamano), pagina, tamano, total = servicio.Contar() });
        });
        representantes.MapGet("/{id:int}", (int id, IRepresentanteService servicio) =>
        {
            var dato = servicio.Obtener(id);
            return dato is null ? Results.NotFound() : Results.Ok(dato);
        });
        representantes.MapPost("/", (Representante representante, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            representante.IdRepresentante = 0;
            try { operaciones.CrearRepresentante(usuario, representante); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            return Results.Created($"/api/representantes/{representante.IdRepresentante}", representante);
        });
        representantes.MapPut("/{id:int}", (int id, Representante representante, IRepresentanteService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.Obtener(id);
            if (anterior is null) return Results.NotFound();
            representante.IdRepresentante = id;
            try { operaciones.ActualizarRepresentante(usuario, anterior, representante); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            return Results.Ok(representante);
        });
        representantes.MapDelete("/{id:int}", (int id, IRepresentanteService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = operaciones.EliminarRepresentante(usuario, id);
                if (eliminado is null) return Results.NotFound();
                return Results.NoContent();
            }
            catch (InvalidOperationException error) { return Results.Conflict(new { mensaje = error.Message }); }
        });

        var estados = routes.MapGroup("/api/estados").WithTags("Estados").RequireAuthorization();
        estados.MapGet("/pagina", (IEstadoService servicio, int pagina = 1, int tamano = 10) =>
        {
            return Results.Ok(new { datos = servicio.ObtenerPagina(pagina, tamano), pagina, tamano, total = servicio.Contar() });
        });
        estados.MapGet("/{id:int}", (int id, IEstadoService servicio) =>
        {
            var dato = servicio.Obtener(id);
            return dato is null ? Results.NotFound() : Results.Ok(dato);
        });
        estados.MapPost("/", (Estado estado, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            estado.idEstado = 0;
            try { operaciones.CrearEstado(usuario, estado); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            return Results.Created($"/api/estados/{estado.idEstado}", estado);
        });
        estados.MapPut("/{id:int}", (int id, Estado estado, IEstadoService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.Obtener(id);
            if (anterior is null) return Results.NotFound();
            estado.idEstado = id;
            try { operaciones.ActualizarEstado(usuario, anterior, estado); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            return Results.Ok(estado);
        });
        estados.MapDelete("/{id:int}", (int id, IEstadoService servicio, OperacionesConBitacoraService operaciones, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = operaciones.EliminarEstado(usuario, id);
                if (eliminado is null) return Results.NotFound();
                return Results.NoContent();
            }
            catch (InvalidOperationException error) { return Results.Conflict(new { mensaje = error.Message }); }
        });
    }

}
