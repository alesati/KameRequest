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
            if (!PaginacionValida(pagina, tamano))
                return Results.BadRequest(new { mensaje = "Indique una pagina valida y un tamaño entre 1 y 10." });
            return Results.Ok(new { datos = servicio.ObtenerPagina(pagina, tamano), pagina, tamano, total = servicio.Contar() });
        });
        representantes.MapGet("/{id:int}", (int id, IRepresentanteService servicio) =>
        {
            var dato = servicio.Obtener(id);
            return dato is null ? Results.NotFound() : Results.Ok(dato);
        });
        representantes.MapPost("/", (DatosRepresentante datos, IRepresentanteService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var representante = new Representante { Nombre = datos.Nombre, Email = datos.Email };
            try { representante.IdRepresentante = servicio.Crear(representante); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            bitacora.RegistrarCreacion(usuario, "representante", representante);
            return Results.Created($"/api/representantes/{representante.IdRepresentante}", representante);
        });
        representantes.MapPut("/{id:int}", (int id, DatosRepresentante datos, IRepresentanteService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.Obtener(id);
            if (anterior is null) return Results.NotFound();
            var representante = new Representante { IdRepresentante = id, Nombre = datos.Nombre, Email = datos.Email };
            try { servicio.Actualizar(representante); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            bitacora.RegistrarActualizacion(usuario, "representante", anterior, representante);
            return Results.Ok(representante);
        });
        representantes.MapDelete("/{id:int}", (int id, IRepresentanteService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = servicio.EliminarSeguro(id);
                if (eliminado is null) return Results.NotFound();
                bitacora.RegistrarEliminacion(usuario, "representante", eliminado);
                return Results.NoContent();
            }
            catch (InvalidOperationException error) { return Results.Conflict(new { mensaje = error.Message }); }
        });

        var estados = routes.MapGroup("/api/estados").WithTags("Estados").RequireAuthorization();
        estados.MapGet("/pagina", (IEstadoService servicio, int pagina = 1, int tamano = 10) =>
        {
            if (!PaginacionValida(pagina, tamano))
                return Results.BadRequest(new { mensaje = "Indique una pagina valida y un tamaño entre 1 y 10." });
            return Results.Ok(new { datos = servicio.ObtenerPagina(pagina, tamano), pagina, tamano, total = servicio.Contar() });
        });
        estados.MapGet("/{id:int}", (int id, IEstadoService servicio) =>
        {
            var dato = servicio.Obtener(id);
            return dato is null ? Results.NotFound() : Results.Ok(dato);
        });
        estados.MapPost("/", (DatosEstado datos, IEstadoService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var estado = new Estado { Nombre = datos.Nombre };
            try { estado.idEstado = servicio.Crear(estado); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            bitacora.RegistrarCreacion(usuario, "estado", estado);
            return Results.Created($"/api/estados/{estado.idEstado}", estado);
        });
        estados.MapPut("/{id:int}", (int id, DatosEstado datos, IEstadoService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            var anterior = servicio.Obtener(id);
            if (anterior is null) return Results.NotFound();
            var estado = new Estado { idEstado = id, Nombre = datos.Nombre };
            try { servicio.Actualizar(estado); }
            catch (RegistroDuplicadoException error) { return Results.Conflict(new { mensaje = error.Message }); }
            catch (ArgumentException error) { return Results.BadRequest(new { mensaje = error.Message }); }
            bitacora.RegistrarActualizacion(usuario, "estado", anterior, estado);
            return Results.Ok(estado);
        });
        estados.MapDelete("/{id:int}", (int id, IEstadoService servicio, IBitacoraService bitacora, ClaimsPrincipal usuario) =>
        {
            try
            {
                var eliminado = servicio.EliminarSeguro(id);
                if (eliminado is null) return Results.NotFound();
                bitacora.RegistrarEliminacion(usuario, "estado", eliminado);
                return Results.NoContent();
            }
            catch (InvalidOperationException error) { return Results.Conflict(new { mensaje = error.Message }); }
        });
    }

    private static bool PaginacionValida(int pagina, int tamano) =>
        pagina >= 1 && tamano is >= 1 and <= 10 && (long)(pagina - 1) * tamano <= int.MaxValue;
}

// Datos editables de un representante.
public class DatosRepresentante
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

// Datos editables de un estado.
public class DatosEstado
{
    public string Nombre { get; set; } = string.Empty;
}
