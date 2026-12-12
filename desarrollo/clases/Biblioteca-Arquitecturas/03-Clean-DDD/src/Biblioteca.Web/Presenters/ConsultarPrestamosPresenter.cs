using Biblioteca.UseCases.ConsultarPrestamos;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Presenters;

/// <summary>Presentador: convierte el resultado del caso de uso en una respuesta HTTP.</summary>
public class ConsultarPrestamosPresenter : IConsultarPrestamosOutputPort
{
    public IActionResult Resultado { get; private set; } = new StatusCodeResult(StatusCodes.Status500InternalServerError);

    public void Presentar(IReadOnlyList<PrestamoActivoDto> prestamos) =>
        Resultado = new OkObjectResult(prestamos);

    public void SocioNoEncontrado(Guid socioId) =>
        Resultado = new NotFoundObjectResult($"No existe el socio {socioId}.");
}
