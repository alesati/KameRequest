using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// Expone las opciones que se muestran en los formularios de solicitudes.
public static class CatalogoEndpoints
{
    public static void MapCatalogoEndpoints(this IEndpointRouteBuilder routes)
    {
        // Opciones utilizadas en los formularios de solicitudes.
        routes.MapGet("/api/representantes", (IRepresentanteService servicio) =>
            Results.Ok(servicio.Listar().Select(representante => new
            {
                representante.IdRepresentante,
                representante.Nombre
            })))
            .WithTags("Representantes")
            .RequireAuthorization();

        routes.MapGet("/api/estados", (ISolicitudService servicio) =>
            Results.Ok(servicio.ListarEstados().Select(estado => new
            {
                estado.IdEstado,
                estado.Nombre
            })))
            .WithTags("Estados")
            .RequireAuthorization();
    }
}
