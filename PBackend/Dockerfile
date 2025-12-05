# etapa 1: build de la aplicación
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# se copia la solución y los csproj para restaurar dependencias
COPY *.sln ./
COPY PBackend/PBackend.csproj PBackend/
COPY PBackend.Tests/PBackend.Tests.csproj PBackend.Tests/
RUN dotnet restore

# se copia el resto del código y se compila en modo Release
COPY PBackend/. PBackend/
WORKDIR /src/PBackend
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# etapa 2: imagen final de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# se copia lo publicado desde la etapa de build
COPY --from=build /app/publish .

# la API escuchará en el puerto 8080 dentro del contenedor
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# comando de entrada
ENTRYPOINT ["dotnet", "PBackend.dll"]
