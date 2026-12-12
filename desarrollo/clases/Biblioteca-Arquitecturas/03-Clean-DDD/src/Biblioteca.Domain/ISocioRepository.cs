namespace Biblioteca.Domain;

/// <summary>Repositorio del agregado Socio. La interfaz es del dominio.</summary>
public interface ISocioRepository
{
    Socio? ObtenerPorId(Guid id);
    void Guardar(Socio socio);
}
