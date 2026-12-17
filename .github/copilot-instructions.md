# Proyecto
API REST en .NET 10 y C# 14, con controladores, EF Core y SQL Server.

## Carpetas y responsabilidades
- Controllers: reciben la petición, llaman a un servicio y devuelven la respuesta.
- Services: toda la lógica de negocio. Interfaz + implementación.
- Repositories: único lugar que consulta el DbContext. Interfaz + implementación.
- Data: DbContext, configuraciones de EF Core y migraciones.
- Models: entidades que representan tablas.
- Dtos: contratos de entrada y salida de la API.
- Exceptions: excepciones personalizadas y su manejador global.

## Flujo obligatorio
Controller -> Service -> Repository -> DbContext
- Un controlador nunca usa repositorios ni el DbContext.
- Un servicio nunca usa el DbContext ni tipos HTTP (HttpContext, IActionResult).
- Los modelos nunca salen por la API: mapear a DTOs en el servicio.

## Reglas generales
- Antes de crear código, busca un caso similar y sigue su patrón.
- Inyección de dependencias con constructores primarios; registrar en Program.cs como Scoped.
- async/await y CancellationToken en toda operación de I/O.
- Nullable habilitado; no usar .Result ni .Wait().
- No agregar paquetes NuGet ni modificar migraciones existentes sin preguntar.
- Al terminar, ejecutar `dotnet build` (y `dotnet test` si hay pruebas).
