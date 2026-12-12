using Biblioteca.Application.Ports.In;
using Biblioteca.Domain;

namespace Biblioteca.Application.UseCases;

/// <summary>Caso de uso SIN lógica de negocio: solo consulta y traduce.</summary>
public class ConsultarPrestamosActivos : IConsultarPrestamosActivos
{
    private readonly ISocioRepository _socios;

    public ConsultarPrestamosActivos(ISocioRepository socios) => _socios = socios;

    public IReadOnlyList<PrestamoActivoResponse> Ejecutar(ConsultarPrestamosActivosQuery query)
    {
        var socio = _socios.ObtenerPorId(query.SocioId)
                    ?? throw new SocioNoEncontradoException(query.SocioId);

        return socio.PrestamosActivos
            .Select(p => new PrestamoActivoResponse(p.Id, p.EjemplarId, p.Vence))
            .ToList();
    }
}
