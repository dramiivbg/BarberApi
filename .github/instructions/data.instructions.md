---
applyTo: "**/{Data,Repositories,Models}/**/*.cs"
---
- Configurar entidades con IEntityTypeConfiguration<T> en Data/Configurations.
- Definir longitudes, índices, claves foráneas y precisión de decimales.
- AsNoTracking() en lecturas; proyectar o paginar en vez de traer tablas enteras.
- Solo LINQ o SQL parametrizado (FromSql). Nunca concatenar datos en SQL.
- Los repositorios no contienen reglas de negocio.
