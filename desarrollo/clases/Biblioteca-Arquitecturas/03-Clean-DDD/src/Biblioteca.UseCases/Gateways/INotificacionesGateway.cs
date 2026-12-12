namespace Biblioteca.UseCases.Gateways;

/// <summary>Gateway: lo que el caso de uso necesita del exterior.</summary>
public interface INotificacionesGateway
{
    void AvisarPrestamo(Guid socioId, DateTime vence);
}
