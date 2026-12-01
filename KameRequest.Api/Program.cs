using System.Security.Claims;
using KameRequest.Api;
using KameRequest.Repository;
using KameRequest.Repository.Repositories;
using KameRequest.Services;
using KameRequest.Services.Abstract;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json.Serialization.Metadata;
using KameRequest.Models;

var builder = WebApplication.CreateBuilder(args);
var clave = ConfiguracionJwt.ObtenerClave(builder.Configuration);

// Los campos omitidos quedan vacios para que Services aplique sus validaciones.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    var resolver = new DefaultJsonTypeInfoResolver();
    resolver.Modifiers.Add(tipo =>
    {
        if (tipo.Type == typeof(Solicitud))
            tipo.CreateObject = () => new Solicitud { FechaIngreso = default };
        else if (tipo.Type == typeof(TareaSolicitud))
            tipo.CreateObject = () => new TareaSolicitud { Fecha = default };
        else if (tipo.Type == typeof(DesgloseSolicitud))
            tipo.CreateObject = () => new DesgloseSolicitud { Anio = 0, PorcentajeCobro = 0 };
    });
    options.SerializerOptions.TypeInfoResolver = resolver;
});

// Swagger permite consultar y probar las rutas de la API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }] = Array.Empty<string>()
    });
});
// Registra la conexion, los repositorios y los servicios de KameRequest.
builder.Services.AddScoped<IDbConnectionFactory, MySqlConnectionFactory>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<SolicitudRepository>();
builder.Services.AddScoped<ParticipacionRepository>();
builder.Services.AddScoped<RepresentanteRepository>();
builder.Services.AddScoped<BitacoraRepository>();
builder.Services.AddScoped<DesgloseRepository>();
builder.Services.AddScoped<TareaRepository>();
builder.Services.AddScoped<EstadoRepository>();
builder.Services.AddScoped<ReporteRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ISolicitudService, SolicitudService>();
builder.Services.AddScoped<IRepresentanteService, RepresentanteService>();
builder.Services.AddScoped<IDesgloseService, DesgloseService>();
builder.Services.AddScoped<ITareaService, TareaService>();
builder.Services.AddScoped<IEstadoService, EstadoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IBitacoraService, BitacoraService>();
builder.Services.AddScoped<OperacionesConBitacoraService>();
builder.Services.AddScoped<INotificacionesCorreoService, NotificacionesDesactivadas>();
builder.Services.AddScoped<IVencimientoService, VencimientoService>();

// Solo una aplicacion debe ejecutar el proceso automatico.
if (builder.Configuration.GetValue<bool>("Vencimientos:Activo"))
    builder.Services.AddHostedService<ProcesoVencimientoBackgroundService>();
// Valida la firma, el emisor y la vigencia del token recibido.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = ConfiguracionJwt.Emisor,
        ValidateAudience = true, ValidAudience = ConfiguracionJwt.Audiencia,
        ValidateLifetime = true, ClockSkew = TimeSpan.Zero,
        ValidateIssuerSigningKey = true, IssuerSigningKey = clave,
        ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
    };
    // Comprueba que la cuenta siga activa y conserve su rol.
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = context =>
        {
            var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var rol = context.Principal?.FindFirstValue(ClaimTypes.Role);
            var usuarios = context.HttpContext.RequestServices.GetRequiredService<IUsuarioService>();
            if (!int.TryParse(id, out var numero) || !usuarios.SesionValida(numero, rol))
                context.Fail("La cuenta no esta disponible.");
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});
// En produccion se configuran los origenes permitidos de React.
var origenesReact = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [];
if (builder.Environment.IsDevelopment() && origenesReact.Length == 0)
    origenesReact = ["http://localhost:5173", "https://localhost:5173"];
builder.Services.AddCors(options => options.AddPolicy("React", policy =>
{
    if (origenesReact.Length > 0)
        policy.WithOrigins(origenesReact).AllowAnyHeader().AllowAnyMethod().WithExposedHeaders("Location");
}));

var app = builder.Build();
// Guarda los errores tecnicos y devuelve un mensaje general al cliente.
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    AllowStatusCode404Response = true,
    ExceptionHandler = async contexto =>
    {
        var excepcion = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (excepcion is ValidacionException validacion)
        {
            contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
            await contexto.Response.WriteAsJsonAsync(new { mensaje = validacion.Message });
            return;
        }
        if (excepcion is RecursoNoEncontradoException)
        {
            contexto.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }
        if (excepcion is not null)
        {
            try
            {
                contexto.RequestServices.GetRequiredService<IBitacoraService>()
                    .RegistrarErrorTecnico(contexto.User, contexto.Request.Path, excepcion);
            }
            catch (Exception falloBitacora)
            {
                app.Logger.LogError(falloBitacora, "No se pudo registrar el error tecnico en bitacora.");
            }
        }
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(new { mensaje = "No fue posible completar la solicitud." });
    }
});
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("React");
app.UseAuthentication();
app.UseAuthorization();
// Registra consultas exitosas de los mantenimientos sin duplicar los reportes.
app.Use(async (contexto, siguiente) =>
{
    await siguiente();
    try
    {
        contexto.RequestServices.GetRequiredService<IBitacoraService>().RegistrarConsultaHttp(
            contexto.User, contexto.Request.Method, contexto.Request.Path.Value ?? string.Empty,
            contexto.Response.StatusCode, contexto.GetEndpoint() is not null);
    }
    catch (Exception errorBitacora)
    {
        app.Logger.LogError(errorBitacora, "No se pudo registrar la consulta en bitacora.");
    }
});
// Habilita las rutas de cada modulo.
app.MapEstadoApiEndpoints();
app.MapAutenticacionEndpoints();
app.MapSolicitudEndpoints();
app.MapCatalogoEndpoints();
app.MapMantenimientoEndpoints();
app.MapDesgloseEndpoints();
app.MapTareaEndpoints();
app.MapUsuarioEndpoints();
app.MapReporteEndpoints();
app.Run();
