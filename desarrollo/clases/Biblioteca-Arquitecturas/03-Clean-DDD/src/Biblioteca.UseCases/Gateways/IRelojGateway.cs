namespace Biblioteca.UseCases.Gateways;

/// <summary>Gateway: lo que el caso de uso necesita del exterior.</summary>
public interface IRelojGateway
{
    DateTime Ahora { get; }
}
