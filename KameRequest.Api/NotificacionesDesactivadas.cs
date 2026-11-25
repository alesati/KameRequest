using System.Security.Claims;
using KameRequest.Services.Abstract;

namespace KameRequest.Api;

// La API no envia correos; la aplicacion Razor conserva su configuracion.
public class NotificacionesDesactivadas : INotificacionesCorreoService
{
    public void EnviarCorreoCambioEstadoManual(ClaimsPrincipal usuario, string? destinatario,
        string estadoAnterior, string estadoNuevo, string consecutivo)
    {
    }

    public void EnviarCorreoCambioEstadoAuto(int idSolicitud)
    {
    }
}
