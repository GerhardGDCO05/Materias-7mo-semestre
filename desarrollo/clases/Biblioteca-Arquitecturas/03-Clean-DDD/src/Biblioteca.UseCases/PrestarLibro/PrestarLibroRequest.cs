namespace Biblioteca.UseCases.PrestarLibro;

public record PrestarLibroRequest(Guid SocioId, Guid EjemplarId);

public record PrestarLibroResponse(Guid PrestamoId, DateTime Vence);
