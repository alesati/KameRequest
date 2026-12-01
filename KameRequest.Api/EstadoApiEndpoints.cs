namespace KameRequest.Api;

// Permite comprobar si la API responde sin iniciar sesion.
public static class EstadoApiEndpoints
{
    public static void MapEstadoApiEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/estado", () => Results.Ok(new { estado = "Disponible" }))
            .AllowAnonymous()
            .WithTags("Estado")
            .WithName("ObtenerEstadoApi");
    }
}
