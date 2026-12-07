using KameRequest.Models;
using KameRequest.Repository.Repositories;
using KameRequest.Services.Abstract;

namespace KameRequest.Services;

// entrega los datos de los reportes sin exponer consultas SQL a las pantallas
public class ReporteService(ReporteRepository repositorio, SolicitudRepository solicitudes) : IReporteService
{
    public bool PeriodoValido(int mes, int anio) => mes is >= 1 and <= 12 && anio is >= 1000 and <= 9999;

    public bool ParametrosUsuarioValidos(string usuario, int mes, int anio) =>
        !string.IsNullOrWhiteSpace(usuario) && PeriodoValido(mes, anio);

    public bool ParametrosSolicitudValidos(int idSolicitud, int mes, int anio) =>
        idSolicitud > 0 && PeriodoValido(mes, anio);

    public decimal TotalHoras(IEnumerable<TareaReporteDto> tareas) => tareas.Sum(tarea => tarea.HorasInvertidas);

    public IReadOnlyList<string> ListarUsuariosConTareas()
    {
        return repositorio.ListarUsuariosConTareas();
    }

    public IReadOnlyList<TareaReporteDto> TareasPorUsuario(string usuario, int mes, int anio)
    {
        if (!ParametrosUsuarioValidos(usuario, mes, anio))
            throw new ValidacionException("Indique el usuario y un periodo valido.");
        return repositorio.TareasPorUsuario(usuario, mes, anio);
    }

    public (IReadOnlyList<TareaReporteDto> Datos, int Cantidad, decimal TotalHoras) TareasPorUsuarioPaginadas(string usuario, int mes, int anio, int pagina, int tamano)
    {
        if (!ParametrosUsuarioValidos(usuario, mes, anio))
            throw new ValidacionException("Indique el usuario y un periodo valido.");
        ValidacionPaginacion.Validar(pagina, tamano, 10);
        var datos = repositorio.TareasPorUsuario(usuario, mes, anio, pagina, tamano);
        var (cantidad, totalHoras) = repositorio.TotalesTareasPorUsuario(usuario, mes, anio);
        return (datos, cantidad, totalHoras);
    }

    public IReadOnlyList<TareaReporteDto> TareasPorSolicitud(int idSolicitud, int mes, int anio)
    {
        if (!ParametrosSolicitudValidos(idSolicitud, mes, anio))
            throw new ValidacionException("Indique la solicitud y un periodo valido.");
        return repositorio.TareasPorSolicitud(idSolicitud, mes, anio);
    }

    public (Solicitud Solicitud, IReadOnlyList<TareaReporteDto> Datos) ReportePorSolicitud(int idSolicitud, int mes, int anio)
    {
        if (!ParametrosSolicitudValidos(idSolicitud, mes, anio))
            throw new ValidacionException("Indique la solicitud y un periodo valido.");
        var solicitud = solicitudes.Obtener(idSolicitud)
            ?? throw new RecursoNoEncontradoException("No se encontro la solicitud.");
        return (solicitud, repositorio.TareasPorSolicitud(idSolicitud, mes, anio));
    }

    public IReadOnlyList<Rpt_FacturacionMes> FacturacionPorMes(int mes, int anio, int pagina, int tamano)
    {
        ValidarPeriodo(mes, anio);
        ValidacionPaginacion.Validar(pagina, tamano, 10);
        return repositorio.FacturacionPorMes(mes, anio, pagina, tamano);
    }

    // cuenta las filas para calcular cuantas paginas mostrar
    public int ContarFacturacionPorMes(int mes, int anio)
    {
        ValidarPeriodo(mes, anio);
        return repositorio.ContarFacturacionPorMes(mes, anio);
    }

    // conserva los totales de todo el periodo aunque la tabla este paginada
    public Rpt_FacturacionMes TotalesFacturacionPorMes(int mes, int anio)
    {
        ValidarPeriodo(mes, anio);
        return repositorio.TotalesFacturacionPorMes(mes, anio);
    }

    private void ValidarPeriodo(int mes, int anio)
    {
        if (!PeriodoValido(mes, anio))
            throw new ValidacionException("Indique un periodo valido.");
    }
}

