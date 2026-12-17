---
agent: agent
description: Crea un CRUD completo respetando las capas
---
Crea el recurso ${input:nombre}. Primero muestra el plan y los campos y espera confirmación.
Luego genera: Model, configuración y DbSet en Data, DTOs, repositorio, servicio,
excepciones necesarias, controlador y registro en Program.cs.
Indica el comando de migración, sin ejecutar `database update`.
