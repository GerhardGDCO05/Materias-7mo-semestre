namespace Biblioteca.Application.Ports.Out;

/// <summary>Puerto de SALIDA: lo que el sistema necesita. Lo define el interior.</summary>
public interface INotificador
{
    void AvisarPrestamo(Guid socioId, DateTime vence);
}
