using Biblioteca.Application;
using Biblioteca.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Api.Controllers;

[ApiController]
[Route("api")]
public class PrestamosController : ControllerBase
{
    private readonly PrestamoAppService _servicio;

    public PrestamosController(PrestamoAppService servicio) => _servicio = servicio;

    [HttpGet("socios/{socioId:guid}/prestamos")]
    public IActionResult ObtenerPrestamosActivos(Guid socioId)
    {
        try
        {
            return Ok(_servicio.ObtenerPrestamosActivos(socioId));
        }
        catch (SocioNoEncontradoException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("prestamos")]
    public IActionResult Prestar(PrestarRequest request)
    {
        try
        {
            var prestamo = _servicio.Prestar(request.SocioId, request.EjemplarId);
            return StatusCode(StatusCodes.Status201Created, prestamo);
        }
        catch (SocioNoEncontradoException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ReglaDeNegocioException ex)
        {
            return Conflict(ex.Message);
        }
    }
}

public record PrestarRequest(Guid SocioId, Guid EjemplarId);
