using Biblioteca.UseCases.PrestarLibro;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Presenters;

/// <summary>Presentador: convierte el resultado del caso de uso en una respuesta HTTP.</summary>
public class PrestarLibroPresenter : IPrestarLibroOutputPort
{
    public IActionResult Resultado { get; private set; } = new StatusCodeResult(StatusCodes.Status500InternalServerError);

    public void Prestado(PrestarLibroResponse response) =>
        Resultado = new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };

    public void SocioNoEncontrado(Guid socioId) =>
        Resultado = new NotFoundObjectResult($"No existe el socio {socioId}.");

    public void ReglaDeNegocioRota(string mensaje) =>
        Resultado = new ConflictObjectResult(mensaje);
}
