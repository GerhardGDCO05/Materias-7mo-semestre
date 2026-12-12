namespace Biblioteca.Infrastructure;

/// <summary>Clase concreta de infraestructura. En capas, la capa de arriba la usa directamente.</summary>
public class NotificadorConsola
{
    public void AvisarPrestamo(Guid socioId, DateTime vence) =>
        Console.WriteLine($"[Aviso] Socio {socioId}: su préstamo vence el {vence:yyyy-MM-dd}.");
}
