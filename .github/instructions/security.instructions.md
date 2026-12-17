---
applyTo: "**/*.{cs,json}"
---
- Sin secretos ni cadenas de conexión con contraseña en el repositorio: user-secrets en desarrollo, un vault en producción.
- Autenticación JWT validando emisor, audiencia, firma y expiración. FallbackPolicy que exija usuario autenticado.
- HTTPS y HSTS; CORS solo con orígenes conocidos.
- Rate limiting en login y endpoints públicos.
- Conexión a SQL Server cifrada y con un usuario de mínimos privilegios.
- No registrar contraseñas, tokens ni datos personales.
