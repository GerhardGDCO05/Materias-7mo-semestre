using Biblioteca.Application.Ports.Out;

namespace Biblioteca.Adapters.Out;

/// <summary>Adaptador de SALIDA: conecta el puerto INotificador con la consola.</summary>
public class NotificadorConsola : INotificador
{
    public void AvisarPrestamo(Guid socioId, DateTime vence) =>
        Console.WriteLine($"[Aviso] Socio {socioId}: su préstamo vence el {vence:yyyy-MM-dd}.");
}
