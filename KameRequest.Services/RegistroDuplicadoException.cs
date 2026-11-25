namespace KameRequest.Services;

// Identifica los conflictos por datos unicos sin confundirlos con otras validaciones.
public class RegistroDuplicadoException(string mensaje) : ArgumentException(mensaje);
