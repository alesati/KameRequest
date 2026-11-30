using KameRequest.Models;

namespace KameRequest.Services.Abstract;

// contrato para las tareas que se registran dentro de una solicitud
public interface ITareaService
{
    IReadOnlyList<TareaSolicitud> ObtenerPaginaPorSolicitud(int idSolicitud, int pagina, int tamano);
    int ContarPorSolicitud(int idSolicitud);
    TareaSolicitud? Obtener(int id);
    TareaSolicitud? ObtenerDeSolicitud(int idSolicitud, int idTarea);
    int Crear(TareaSolicitud tarea);
    void Actualizar(TareaSolicitud tarea);
    int Eliminar(int id);
    int CrearParaSolicitud(int idSolicitud, int idUsuario, TareaSolicitud tarea);
    TareaSolicitud ActualizarParaSolicitud(int idSolicitud, TareaSolicitud tarea);
    TareaSolicitud? EliminarDeSolicitud(int idSolicitud, int idTarea);
}
