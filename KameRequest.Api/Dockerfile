FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilacion
WORKDIR /src

# Copia las capas necesarias para compilar la API.
COPY KameRequest.Api/ KameRequest.Api/
COPY KameRequest.Services/ KameRequest.Services/
COPY KameRequest.Repository/ KameRequest.Repository/
COPY KameRequest.Entities/ KameRequest.Entities/

RUN dotnet publish KameRequest.Api/KameRequest.Api.csproj -c Release -o /publicacion

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS ejecucion
WORKDIR /app
COPY --from=compilacion /publicacion/ ./

# Render envia las peticiones al puerto 10000.
ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "KameRequest.Api.dll"]
