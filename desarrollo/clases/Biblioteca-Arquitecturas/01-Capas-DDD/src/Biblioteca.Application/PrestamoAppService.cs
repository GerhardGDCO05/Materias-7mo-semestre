using Biblioteca.Domain;
using Biblioteca.Infrastructure;

namespace Biblioteca.Application;

/// <summary>
/// Servicio de aplicación de la arquitectura en capas.
/// Fíjese en el constructor: recibe CLASES CONCRETAS de la capa de infraestructura.
/// No hay puertos ni interfaces: la capa de arriba conoce a la de abajo.
/// </summary>
public class PrestamoAppService
{
    private readonly SocioRepository _socios;
    private readonly NotificadorConsola _notificador;

    public PrestamoAppService(SocioRepository socios, NotificadorConsola notificador)
    {
        _socios = socios;
        _notificador = notificador;
    }

    // Caso de uso SIN lógica de negocio: solo consulta y traduce.
    public IReadOnlyList<PrestamoDto> ObtenerPrestamosActivos(Guid socioId)
    {
        var socio = _socios.ObtenerPorId(socioId)
                    ?? throw new SocioNoEncontradoException(socioId);

        return socio.PrestamosActivos
            .Select(p => new PrestamoDto(p.Id, p.EjemplarId, p.Vence))
            .ToList();
    }

    // Caso de uso CON lógica de negocio: las reglas viven en Socio.Prestar.
    public PrestamoDto Prestar(Guid socioId, Guid ejemplarId)
    {
        var socio = _socios.ObtenerPorId(socioId)
                    ?? throw new SocioNoEncontradoException(socioId);

        var prestamo = socio.Prestar(ejemplarId, DateTime.UtcNow);   // sin puerto de reloj: se lee directo
        _socios.Guardar(socio);
        _notificador.AvisarPrestamo(socio.Id, prestamo.Vence);

        return new PrestamoDto(prestamo.Id, prestamo.EjemplarId, prestamo.Vence);
    }
}
