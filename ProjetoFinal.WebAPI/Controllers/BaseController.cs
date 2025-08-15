using Assembly.Cinemas.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;

using Microsoft.Extensions.Logging;
using System;

namespace Assembly.Cinemas.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public abstract class BaseController : ControllerBase
    {
        protected readonly ILogger _logger;

        protected BaseController(ILogger logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Retorna 404 se o resultado for nulo, ou 200 com o resultado.
        /// </summary>
        protected IActionResult ResultOrNotFound(object? result)
        {
            return result is null ? NotFound() : Ok(result);
        }

        /// <summary>
        /// Retorna um 400 com mensagem de erro.
        /// </summary>
        protected IActionResult BadRequest(string error)
        {
            return base.BadRequest(new { message = error });
        }

        /// <summary>
        /// Retorna um 500 genérico (uso interno apenas).
        /// </summary>
        protected IActionResult InternalServerError(string? message = "Ocorreu um erro interno.")
        {
            _logger.LogError(message);
            return StatusCode(500, new { message });
        }
    }
}





