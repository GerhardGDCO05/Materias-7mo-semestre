namespace Biblioteca.Application.Ports.Out;

/// <summary>Puerto de SALIDA: lo que el sistema necesita. Lo define el interior.</summary>
public interface IReloj
{
    DateTime Ahora { get; }
}
