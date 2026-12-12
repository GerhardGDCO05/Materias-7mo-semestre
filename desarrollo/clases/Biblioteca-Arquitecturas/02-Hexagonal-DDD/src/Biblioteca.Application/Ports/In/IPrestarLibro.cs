namespace Biblioteca.Application.Ports.In;

/// <summary>Puerto de ENTRADA: lo que el sistema ofrece.</summary>
public interface IPrestarLibro
{
    PrestarLibroResponse Ejecutar(PrestarLibroCommand command);
}

public record PrestarLibroCommand(Guid SocioId, Guid EjemplarId);

public record PrestarLibroResponse(Guid PrestamoId, DateTime Vence);
