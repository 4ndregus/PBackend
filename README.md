# PBackend – Prueba de conocimiento Backend

API REST en **ASP.NET Core 8** que expone un listado de marcas de autos almacenadas en una base de datos **PostgreSQL**, usando **Entity Framework Core**, **xUnit** para pruebas y **Docker Compose** para orquestar API y la base de datos.

---

## Criterios tomados en cuenta

### Para establecer una conexión eficiente a una base de datos PostgreSQL

- Se configuró `AppDbContext` con el proveedor Npgsql de Entity Framework Core.
- La cadena de conexión se define en `appsettings.json` y se sobreescribe por variables de entorno en `docker-compose.yml`.
- En Docker, la API se conecta al host `db`, que corresponde al contenedor de PostgreSQL.

Archivos relacionados:  
`PBackend/Data/AppDbContext.cs`, `PBackend/appsettings.json`, `PBackend/Program.cs`, `docker-compose.yml`.

---

### Diseño y ejecución de migraciones y seed data

- Se generaron migraciones EF Core almacenadas en `PBackend/Migrations/`.
- Se definió un seed con 3 marcas de autos en `AppDbContext.OnModelCreating`.
- Al arrancar la API se llama a `Database.Migrate()` para crear la base, aplicar migraciones y cargar el seed.

Archivos relacionados:  
`PBackend/Data/AppDbContext.cs`, `PBackend/Migrations/`, `PBackend/Program.cs`.

---

### Desarrollo de la API REST para consumir datos desde la base de datos

- Se implementó un controlador `MarcasAutosController` que expone el endpoint `GET /api/MarcasAutos`.
- El endpoint utiliza EF Core para consultar la tabla `MarcasAutos` y devuelve los resultados en JSON.
- La API se documenta mediante Swagger.

Archivo relacionado:  
`PBackend/Controllers/MarcasAutosController.cs`.

---

### Para las pruebas unitarias efectivas utilizando XUnit (porcentaje de cobertura al 70%)

- Se creó el proyecto `PBackend.Tests` con xUnit.
- Se utiliza EF Core InMemory para probar el contexto y el controlador sin depender de una base real.
- Se configuró coverlet para calcular la cobertura y verificar que las pruebas cubren la lógica principal de la API.

Archivos relacionados:  
`PBackend.Tests/MarcasAutosTests.cs`, `PBackend.Tests/PBackend.Tests.csproj`.

Comando para visualizar el porcentaje de cobertura: (`dotnet test PBackend.Tests\PBackend.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura /p:CoverletOutput=./TestResults/ /p:VSTestUseMSBuildOutput=false`)

---

### Configuración de entornos de desarrollo y pruebas con Docker Compose

- Se definió `docker-compose.yml` con los servicios `api` y `db`.
- La API se conecta exclusivamente a la base de datos del contenedor `db`.
- Con un solo comando (`docker compose up --build`) se levanta el entorno completo de desarrollo/pruebas.

Archivos relacionados:  
`docker-compose.yml`, `PBackend/Dockerfile`.

---
