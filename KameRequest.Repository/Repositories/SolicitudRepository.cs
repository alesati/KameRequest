using Dapper;
using KameRequest.Models;

namespace KameRequest.Repository.Repositories;

public class SolicitudRepository(IDbConnectionFactory conexiones)
{
    private const string ConsultaCompleta = """
        SELECT s.IdSolicitud, s.ConsecutivoOficio, s.DocumentoRespuesta, s.DocumentoInicio,
               s.Titulo, s.Descripcion, s.IdRepresentante, s.Observaciones, s.IdEstado,
               s.FechaIngreso, s.FechaRespuesta, s.FechaInicio, s.PublicadaExterna, s.FechaVencimientoPublicacion, e.Nombre AS Estado,
               r.Nombre AS Representante, r.Email AS CorreoRepresentante
        FROM Solicitudes s
        INNER JOIN EstadosSolicitud e ON e.IdEstado = s.IdEstado
        LEFT JOIN Representantes r ON r.IdRepresentante = s.IdRepresentante
        """;
    // busca un registro por su identificador
    public Solicitud? Obtener(int id)
    {
        using var conexion = conexiones.CreateConnection();
        const string condicion = " WHERE s.IdSolicitud = @id;";
        return conexion.QuerySingleOrDefault<Solicitud>(ConsultaCompleta + condicion, new { id });
    }

    // obtiene solo los registros de la pagina solicitada
    public IReadOnlyList<Solicitud> ObtenerPagina(int pagina, int tamano)
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = """
            SELECT s.IdSolicitud, s.ConsecutivoOficio, s.Titulo, s.IdEstado,
                   s.FechaIngreso, s.PublicadaExterna, s.FechaVencimientoPublicacion, e.Nombre AS Estado, r.Nombre AS Representante, r.Email AS CorreoRepresentante
            FROM Solicitudes s
            INNER JOIN EstadosSolicitud e ON e.IdEstado = s.IdEstado
            LEFT JOIN Representantes r ON r.IdRepresentante = s.IdRepresentante
            ORDER BY s.FechaIngreso DESC, s.IdSolicitud DESC
            LIMIT @tamano OFFSET @offset;
            """;
        return conexion.Query<Solicitud>(sql, new { tamano, offset = (pagina - 1) * tamano }).ToList();
    }

    // cuenta los registros para mostrar la paginacion
    public int Contar()
    {
        using var conexion = conexiones.CreateConnection();
        return conexion.ExecuteScalar<int>("SELECT COUNT(*) FROM Solicitudes;");
    }

    public int ObtenerIdEstadoInicial()
    {
        // se usa el id del estado inicial para que funcione aunque se cambie su nombre
        using var conexion = conexiones.CreateConnection();
        const string sql = "SELECT IdEstado FROM EstadosSolicitud WHERE IdEstado = 1 LIMIT 1;";
        return conexion.QuerySingle<int>(sql);
    }

    // guarda un nuevo registro en la base de datos
    public int Crear(Solicitud solicitud)
    {
        using var conexion = conexiones.CreateConnection();
        var estado = ObtenerIdEstadoInicial();
        // El identificador generado pertenece a la misma conexion que hizo el INSERT.
        conexion.Open();
        const string sql = """
            INSERT INTO Solicitudes
                (ConsecutivoOficio, DocumentoRespuesta, DocumentoInicio, Titulo, Descripcion,
                 IdRepresentante, Observaciones, IdEstado, FechaIngreso, FechaRespuesta, FechaInicio)
            VALUES
                (@ConsecutivoOficio, @DocumentoRespuesta, @DocumentoInicio, @Titulo, @Descripcion,
                 @IdRepresentante, @Observaciones, @estado, @FechaIngreso, @FechaRespuesta, @FechaInicio);
            """;
        conexion.Execute(sql, new
        {
            solicitud.ConsecutivoOficio,
            solicitud.DocumentoRespuesta,
            solicitud.DocumentoInicio,
            solicitud.Titulo,
            Descripcion = solicitud.Descripcion ?? string.Empty,
            solicitud.IdRepresentante,
            solicitud.Observaciones,
            estado,
            solicitud.FechaIngreso,
            solicitud.FechaRespuesta,
            solicitud.FechaInicio
        });
        return conexion.ExecuteScalar<int>("SELECT LAST_INSERT_ID();");
    }

    // guarda los cambios realizados al registro
    public void Actualizar(Solicitud solicitud)
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = """
            UPDATE Solicitudes
            SET ConsecutivoOficio = @ConsecutivoOficio,
                DocumentoRespuesta = @DocumentoRespuesta,
                DocumentoInicio = @DocumentoInicio,
                Titulo = @Titulo,
                Descripcion = @Descripcion,
                IdRepresentante = @IdRepresentante,
                Observaciones = @Observaciones,
                IdEstado = @IdEstado,
                FechaIngreso = @FechaIngreso,
                FechaRespuesta = @FechaRespuesta,
                FechaInicio = @FechaInicio
            WHERE IdSolicitud = @IdSolicitud;
            """;
        conexion.Execute(sql, new
        {
            solicitud.IdSolicitud,
            solicitud.ConsecutivoOficio,
            solicitud.DocumentoRespuesta,
            solicitud.DocumentoInicio,
            solicitud.Titulo,
            Descripcion = solicitud.Descripcion ?? string.Empty,
            solicitud.IdRepresentante,
            solicitud.Observaciones,
            solicitud.IdEstado,
            solicitud.FechaIngreso,
            solicitud.FechaRespuesta,
            solicitud.FechaInicio
        });
    }

    // Actualiza la disponibilidad de una solicitud para el modulo externo.
    public void ActualizarPublicacionExterna(int idSolicitud, bool publicada, DateTime? fechaVencimiento)
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = """
            UPDATE Solicitudes
            SET PublicadaExterna = @publicada,
                FechaVencimientoPublicacion = @fechaVencimiento
            WHERE IdSolicitud = @idSolicitud;
            """;
        conexion.Execute(sql, new { idSolicitud, publicada, fechaVencimiento });
    }

    // elimina el registro indicado si no tiene relaciones
    public int Eliminar(int id)
    {
        using var conexion = conexiones.CreateConnection();
        return conexion.Execute("DELETE FROM Solicitudes WHERE IdSolicitud = @id;", new { id });
    }

    public IReadOnlyList<EstadoSolicitud> ListarEstados()
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = "SELECT IdEstado, Nombre FROM EstadosSolicitud ORDER BY IdEstado;";
        return conexion.Query<EstadoSolicitud>(sql).ToList();
    }

    // solo las solicitudes nuevas sin respuesta pueden vencerse automaticamente
    public IReadOnlyList<Solicitud> NuevasSinRespuesta(int idEstadoNueva)
    {
        using var conexion = conexiones.CreateConnection();
        const string condicion = " WHERE s.FechaRespuesta IS NULL AND s.IdEstado = @idEstadoNueva;";
        return conexion.Query<Solicitud>(ConsultaCompleta + condicion, new { idEstadoNueva }).ToList();
    }

    public int? ObtenerIdEstadoPorNombre(string nombre)
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = "SELECT IdEstado FROM EstadosSolicitud WHERE Nombre = @nombre LIMIT 1;";
        return conexion.QuerySingleOrDefault<int?>(sql, new { nombre });
    }

    // actualiza solo si continua nueva y sin respuesta al momento de guardar
    public int MarcarVencida(int idSolicitud, int idEstadoNueva, int idEstadoVencida)
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = """
            UPDATE Solicitudes
            SET IdEstado = @idEstadoVencida
            WHERE IdSolicitud = @idSolicitud
              AND FechaRespuesta IS NULL
              AND IdEstado = @idEstadoNueva;
            """;
        return conexion.Execute(sql, new { idSolicitud, idEstadoNueva, idEstadoVencida });
    }

    public IReadOnlyList<Solicitud> ListarParaReporte()
    {
        using var conexion = conexiones.CreateConnection();
        const string sql = "SELECT IdSolicitud, ConsecutivoOficio, Titulo FROM Solicitudes ORDER BY IdSolicitud DESC;";
        return conexion.Query<Solicitud>(sql).ToList();
    }
}
