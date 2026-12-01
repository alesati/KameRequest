using Microsoft.IdentityModel.Tokens;

namespace KameRequest.Api;

// Centraliza los datos y la clave usados para firmar y validar tokens.
public static class ConfiguracionJwt
{
    public const string Emisor = "KameRequest.Api";
    public const string Audiencia = "KameRequest.React";

    public static SymmetricSecurityKey ObtenerClave(IConfiguration configuracion)
    {
        var valor = configuracion["Jwt:Clave"];
        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(valor ?? string.Empty);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException("Jwt:Clave debe estar en formato Base64.");
        }
        if (bytes.Length < 32)
            throw new InvalidOperationException("Configure Jwt:Clave con al menos 32 bytes aleatorios en Base64.");
        return new SymmetricSecurityKey(bytes);
    }
}
