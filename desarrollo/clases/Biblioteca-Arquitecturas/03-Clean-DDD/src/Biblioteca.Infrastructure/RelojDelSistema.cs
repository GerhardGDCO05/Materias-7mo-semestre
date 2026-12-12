using Biblioteca.UseCases.Gateways;

namespace Biblioteca.Infrastructure;

/// <summary>Implementación del gateway de reloj.</summary>
public class RelojDelSistema : IRelojGateway
{
    public DateTime Ahora => DateTime.UtcNow;
}
