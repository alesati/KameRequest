using System.Text;

namespace KameRequest.Services;

// Los VARCHAR se limitan por caracteres y los TEXT por bytes UTF-8.
internal static class ValidacionLongitud
{
    public static void Caracteres(string? valor, int maximo, string campo)
    {
        if (valor is not null && valor.EnumerateRunes().Count() > maximo)
            throw new ArgumentException($"{campo} no puede superar {maximo} caracteres.");
    }

    public static void Texto(string? valor, string campo)
    {
        if (valor is not null && Encoding.UTF8.GetByteCount(valor) > 65535)
            throw new ArgumentException($"{campo} supera el tamaño permitido (65535 bytes UTF-8).");
    }
}
