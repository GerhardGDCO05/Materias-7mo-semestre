using Biblioteca.Domain;

namespace Biblioteca.UseCases.ConsultarPrestamos;

/// <summary>Caso de uso SIN lógica de negocio. No devuelve nada: le habla al presentador.</summary>
public class ConsultarPrestamosInteractor
{
    private readonly ISocioRepository _socios;

    public ConsultarPrestamosInteractor(ISocioRepository socios) => _socios = socios;

    public void Ejecutar(ConsultarPrestamosRequest request, IConsultarPrestamosOutputPort output)
    {
        var socio = _socios.ObtenerPorId(request.SocioId);
        if (socio is null)
        {
            output.SocioNoEncontrado(request.SocioId);
            return;
        }

        var prestamos = socio.PrestamosActivos
            .Select(p => new PrestamoActivoDto(p.Id, p.EjemplarId, p.Vence))
            .ToList();

        output.Presentar(prestamos);
    }
}
