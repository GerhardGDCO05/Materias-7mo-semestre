using Biblioteca.Domain;
using Biblioteca.UseCases.Gateways;

namespace Biblioteca.UseCases.PrestarLibro;

/// <summary>
/// Caso de uso CON lógica de negocio (las reglas viven en Socio.Prestar).
/// No lanza excepciones hacia afuera ni devuelve datos: informa cada resultado al presentador.
/// </summary>
public class PrestarLibroInteractor
{
    private readonly ISocioRepository _socios;
    private readonly INotificacionesGateway _notificaciones;
    private readonly IRelojGateway _reloj;

    public PrestarLibroInteractor(ISocioRepository socios, INotificacionesGateway notificaciones, IRelojGateway reloj)
    {
        _socios = socios;
        _notificaciones = notificaciones;
        _reloj = reloj;
    }

    public void Ejecutar(PrestarLibroRequest request, IPrestarLibroOutputPort output)
    {
        var socio = _socios.ObtenerPorId(request.SocioId);
        if (socio is null)
        {
            output.SocioNoEncontrado(request.SocioId);
            return;
        }

        try
        {
            var prestamo = socio.Prestar(request.EjemplarId, _reloj.Ahora);
            _socios.Guardar(socio);
            _notificaciones.AvisarPrestamo(socio.Id, prestamo.Vence);
            output.Prestado(new PrestarLibroResponse(prestamo.Id, prestamo.Vence));
        }
        catch (ReglaDeNegocioException ex)
        {
            output.ReglaDeNegocioRota(ex.Message);
        }
    }
}
