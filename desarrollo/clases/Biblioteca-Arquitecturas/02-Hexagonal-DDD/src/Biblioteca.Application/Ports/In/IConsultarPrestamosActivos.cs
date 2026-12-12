namespace Biblioteca.Application.Ports.In;

/// <summary>Puerto de ENTRADA: lo que el sistema ofrece.</summary>
public interface IConsultarPrestamosActivos
{
    IReadOnlyList<PrestamoActivoResponse> Ejecutar(ConsultarPrestamosActivosQuery query);
}

public record ConsultarPrestamosActivosQuery(Guid SocioId);

public record PrestamoActivoResponse(Guid PrestamoId, Guid EjemplarId, DateTime Vence);
