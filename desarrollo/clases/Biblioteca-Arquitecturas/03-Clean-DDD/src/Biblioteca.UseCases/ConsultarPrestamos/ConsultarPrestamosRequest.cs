namespace Biblioteca.UseCases.ConsultarPrestamos;

public record ConsultarPrestamosRequest(Guid SocioId);

public record PrestamoActivoDto(Guid PrestamoId, Guid EjemplarId, DateTime Vence);
