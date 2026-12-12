using Biblioteca.Application.Ports.Out;

namespace Biblioteca.Adapters.Out;

/// <summary>Adaptador de SALIDA: conecta el puerto IReloj con el reloj del sistema.</summary>
public class RelojDelSistema : IReloj
{
    public DateTime Ahora => DateTime.UtcNow;
}
