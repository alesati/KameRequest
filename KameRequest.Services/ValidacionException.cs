namespace KameRequest.Services;

// Identifica errores de datos que el cliente puede corregir.
public class ValidacionException(string mensaje) : ArgumentException(mensaje);
