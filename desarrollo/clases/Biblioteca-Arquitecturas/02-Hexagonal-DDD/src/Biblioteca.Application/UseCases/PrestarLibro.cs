using Biblioteca.Application.Ports.In;
using Biblioteca.Application.Ports.Out;
using Biblioteca.Domain;

namespace Biblioteca.Application.UseCases;

/// <summary>
/// Caso de uso CON lógica de negocio (las reglas viven en Socio.Prestar).
/// Fíjese en el constructor: SOLO recibe interfaces (puertos). Ninguna clase concreta.
/// </summary>
public class PrestarLibro : IPrestarLibro
{
    private readonly ISocioRepository _socios;
    private readonly INotificador _notificador;
    private readonly IReloj _reloj;

    public PrestarLibro(ISocioRepository socios, INotificador notificador, IReloj reloj)
    {
        _socios = socios;
        _notificador = notificador;
        _reloj = reloj;
    }

    public PrestarLibroResponse Ejecutar(PrestarLibroCommand command)
    {
        var socio = _socios.ObtenerPorId(command.SocioId)
                    ?? throw new SocioNoEncontradoException(command.SocioId);

        var prestamo = socio.Prestar(command.EjemplarId, _reloj.Ahora);
        _socios.Guardar(socio);
        _notificador.AvisarPrestamo(socio.Id, prestamo.Vence);

        return new PrestarLibroResponse(prestamo.Id, prestamo.Vence);
    }
}
