namespace KameRequest.Services;

// Comprueba los limites antes de calcular la pagina solicitada.
public static class ValidacionPaginacion
{
    public static bool EsValida(int pagina, int tamano, int maximo) =>
        pagina >= 1 && tamano >= 1 && tamano <= maximo && (long)(pagina - 1) * tamano <= int.MaxValue;

    public static void Validar(int pagina, int tamano, int maximo)
    {
        if (!EsValida(pagina, tamano, maximo))
            throw new ValidacionException($"Indique una pagina valida y un tamaño entre 1 y {maximo}.");
    }
}
