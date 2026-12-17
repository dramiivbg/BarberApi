---
applyTo: "**/{Exceptions/**/*.cs,Program.cs}"
---
- Manejador global con IExceptionHandler, AddProblemDetails() y UseExceptionHandler().
- NotFound -> 404, Conflict -> 409, prohibido -> 403, inesperado -> 500.
- Nunca devolver stack traces ni mensajes internos; registrarlos con ILogger.
