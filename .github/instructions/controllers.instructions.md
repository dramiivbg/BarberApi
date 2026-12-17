---
applyTo: "**/Controllers/**/*.cs"
---
- Heredar de ControllerBase con [ApiController] y [Route("api/[controller]")].
- Devolver ActionResult<TDto> y declarar [ProducesResponseType].
- Sin lógica de negocio ni try/catch: los errores los trata el manejador global.
- [Authorize] por defecto; [AllowAnonymous] solo si se pide.
- Listados siempre paginados, con un tamaño máximo de página.
