using KameRequest.Models;

namespace KameRequest.Services.Abstract;

// contrato para administrar los porcentajes de cobro de una solicitud
public interface IDesgloseService
{
    IReadOnlyList<DesgloseSolicitud> ObtenerPaginaPorSolicitud(int idSolicitud, int pagina, int tamano);
    int ContarPorSolicitud(int idSolicitud);
    decimal SumarPorcentajePorSolicitud(int idSolicitud, int? excluirIdDesglose = null);
    DesgloseSolicitud? Obtener(int id);
    DesgloseSolicitud? ObtenerDeSolicitud(int idSolicitud, int idDesglose);
    int Crear(DesgloseSolicitud desglose);
    void Actualizar(DesgloseSolicitud desglose);
    int Eliminar(int id);
    int CrearParaSolicitud(int idSolicitud, DesgloseSolicitud desglose);
    DesgloseSolicitud ActualizarParaSolicitud(int idSolicitud, DesgloseSolicitud desglose);
    DesgloseSolicitud? EliminarDeSolicitud(int idSolicitud, int idDesglose);
}
