using KameRequest.Models;

namespace KameRequest.Services.Abstract;

// contrato para generar los datos de los reportes
public interface IReporteService
{
    IReadOnlyList<string> ListarUsuariosConTareas();
    bool PeriodoValido(int mes, int anio);
    bool ParametrosUsuarioValidos(string usuario, int mes, int anio);
    bool ParametrosSolicitudValidos(int idSolicitud, int mes, int anio);
    decimal TotalHoras(IEnumerable<TareaReporteDto> tareas);
    IReadOnlyList<TareaReporteDto> TareasPorUsuario(string usuario, int mes, int anio);
    (IReadOnlyList<TareaReporteDto> Datos, int Cantidad, decimal TotalHoras) TareasPorUsuarioPaginadas(string usuario, int mes, int anio, int pagina, int tamano);
    IReadOnlyList<TareaReporteDto> TareasPorSolicitud(int idSolicitud, int mes, int anio);
    (Solicitud Solicitud, IReadOnlyList<TareaReporteDto> Datos) ReportePorSolicitud(int idSolicitud, int mes, int anio);
    IReadOnlyList<Rpt_FacturacionMes> FacturacionPorMes(int mes, int anio, int pagina, int tamano);
    int ContarFacturacionPorMes(int mes, int anio);
    Rpt_FacturacionMes TotalesFacturacionPorMes(int mes, int anio);
}

