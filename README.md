# KameRequest en React

Interfaz de "KameRequest-Front- original" hecha en React, consumiendo `KameRequest.Api`.

## 1. Configurar y levantar la API (.NET 10 + MySQL)

Desde la carpeta de `KameRequest-API`:

    cd KameRequest.Api
    dotnet user-secrets set "ConnectionStrings:MySql" "<su cadena de conexion>"
    dotnet user-secrets set "Seguridad:ClaveAes" "<la MISMA clave que usa la aplicacion actual>"
    dotnet user-secrets set "Jwt:Clave" "<al menos 32 bytes aleatorios en Base64>"
    dotnet run --launch-profile http

Queda en http://localhost:5090 (documentacion en /swagger).

- `Seguridad:ClaveAes` debe ser la misma con la que se cifraron las contraseñas; si cambia, nadie podra entrar.
- La API no crea el usuario administrador inicial. Con una base vacia, ejecute primero la aplicacion Razor una vez.

## 2. Levantar el front (Node 20 o superior)

    npm install
    npm run dev

Abrir http://localhost:5173. Es el puerto que la API permite por CORS en desarrollo.

Si la API esta en otra direccion, copie `.env.example` como `.env` y cambie `VITE_API_URL`.

Para publicar: `npm run build` genera `dist/`. El servidor debe devolver `index.html` en cualquier ruta,
y la API debe tener el dominio del front en `Cors:Origenes`.

## Estructura

    src/paginas/       una pantalla por archivo
    src/componentes/   menu, ventanas, formularios, tareas, desgloses, reportes
    src/utilidades/    llamadas a la API, rutas, formatos
    src/estilos/       site.css y Bootstrap 5.1 originales; react.css con los ajustes

## Diferencias con la aplicacion original (por como funciona la API)

| Tema | Original | React + API |
|---|---|---|
| Login fallido | Distingue usuario bloqueado o inactivo | Solo "Usuario y/o contraseña incorrectos" (la API responde 401 sin motivo) |
| Cerrar sesion | Queda en bitacora | No queda registrado (no hay ruta en la API) |
| Cambio de estado de una solicitud | Envia correo | No envia correo (la API usa `NotificacionesDesactivadas`) |
| Solicitudes vencidas | Proceso automatico siempre activo | Solo si la API tiene `Vencimientos:Activo = true` |
| Horas y montos de desglose | Acepta 0 | La API exige valores mayores que 0 |
| Errores al guardar | Abre una pagina aparte | Se muestran dentro de la misma ventana |
| Paginas sueltas Crear/Editar | Existen por direccion directa | No se hicieron; todo se hace en las ventanas del listado |
| Sesion | Cookie | Token guardado por pestaña; una pestaña nueva pide ingresar otra vez |

La pantalla de Participaciones (portal externo) no esta en el front original y la API no la expone, por eso no se incluyo.
