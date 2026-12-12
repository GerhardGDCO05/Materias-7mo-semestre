using Biblioteca.UseCases.Gateways;

namespace Biblioteca.Infrastructure;

/// <summary>Implementación del gateway de notificaciones.</summary>
public class NotificacionesConsola : INotificacionesGateway
{
    public void AvisarPrestamo(Guid socioId, DateTime vence) =>
        Console.WriteLine($"[Aviso] Socio {socioId}: su préstamo vence el {vence:yyyy-MM-dd}.");
}
