using Biblioteca.UseCases.ConsultarPrestamos;
using Biblioteca.UseCases.PrestarLibro;
using Biblioteca.Web.Presenters;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

/// <summary>
/// Adaptador de interfaz: crea el presentador, ejecuta el caso de uso y devuelve lo que el presentador armó.
/// El controlador no decide qué respuesta HTTP corresponde: eso lo hace el presentador.
/// </summary>
[ApiController]
[Route("api")]
public class PrestamosController : ControllerBase
{
    private readonly PrestarLibroInteractor _prestarLibro;
    private readonly ConsultarPrestamosInteractor _consultarPrestamos;

    public PrestamosController(PrestarLibroInteractor prestarLibro, ConsultarPrestamosInteractor consultarPrestamos)
    {
        _prestarLibro = prestarLibro;
        _consultarPrestamos = consultarPrestamos;
    }

    [HttpGet("socios/{socioId:guid}/prestamos")]
    public IActionResult ObtenerPrestamosActivos(Guid socioId)
    {
        var presentador = new ConsultarPrestamosPresenter();
        _consultarPrestamos.Ejecutar(new ConsultarPrestamosRequest(socioId), presentador);
        return presentador.Resultado;
    }

    [HttpPost("prestamos")]
    public IActionResult Prestar(PrestarLibroRequest request)
    {
        var presentador = new PrestarLibroPresenter();
        _prestarLibro.Ejecutar(request, presentador);
        return presentador.Resultado;
    }
}
