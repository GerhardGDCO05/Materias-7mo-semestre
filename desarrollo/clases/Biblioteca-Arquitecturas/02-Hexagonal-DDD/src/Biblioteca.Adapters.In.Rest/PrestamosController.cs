using Biblioteca.Application;
using Biblioteca.Application.Ports.In;
using Biblioteca.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Adapters.In.Rest;

/// <summary>
/// Adaptador de ENTRADA: traduce HTTP a los puertos del interior.
/// Depende de las interfaces IPrestarLibro e IConsultarPrestamosActivos, nunca de las clases de los casos de uso.
/// </summary>
[ApiController]
[Route("api")]
public class PrestamosController : ControllerBase
{
    private readonly IPrestarLibro _prestarLibro;
    private readonly IConsultarPrestamosActivos _consultarPrestamos;

    public PrestamosController(IPrestarLibro prestarLibro, IConsultarPrestamosActivos consultarPrestamos)
    {
        _prestarLibro = prestarLibro;
        _consultarPrestamos = consultarPrestamos;
    }

    [HttpGet("socios/{socioId:guid}/prestamos")]
    public IActionResult ObtenerPrestamosActivos(Guid socioId)
    {
        try
        {
            return Ok(_consultarPrestamos.Ejecutar(new ConsultarPrestamosActivosQuery(socioId)));
        }
        catch (SocioNoEncontradoException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPost("prestamos")]
    public IActionResult Prestar(PrestarLibroHttpRequest request)
    {
        try
        {
            var respuesta = _prestarLibro.Ejecutar(new PrestarLibroCommand(request.SocioId, request.EjemplarId));
            return StatusCode(StatusCodes.Status201Created, respuesta);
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

/// <summary>Modelo propio del adaptador HTTP. Se traduce al comando del puerto.</summary>
public record PrestarLibroHttpRequest(Guid SocioId, Guid EjemplarId);
