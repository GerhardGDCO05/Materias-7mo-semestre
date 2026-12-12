using System.Collections.Concurrent;
using Biblioteca.Domain;

namespace Biblioteca.Infrastructure;

/// <summary>Almacén en memoria con tres socios de ejemplo, para poder probar sin base de datos.</summary>
public class SocioRepositoryEnMemoria : ISocioRepository
{
    public static readonly Guid SocioSinPrestamos = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid SocioConMulta = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid SocioConTresPrestamos = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private readonly ConcurrentDictionary<Guid, Socio> _socios = new();

    public SocioRepositoryEnMemoria()
    {
        _socios[SocioSinPrestamos] = new Socio(SocioSinPrestamos, "Ana Pérez");

        var conMulta = new Socio(SocioConMulta, "Luis Gómez");
        conMulta.AplicarMulta(5m);
        _socios[SocioConMulta] = conMulta;

        var conTres = new Socio(SocioConTresPrestamos, "María Rojas");
        for (var i = 0; i < 3; i++)
            conTres.Prestar(Guid.NewGuid(), DateTime.UtcNow.AddDays(-1));
        _socios[SocioConTresPrestamos] = conTres;
    }

    public Socio? ObtenerPorId(Guid id) => _socios.TryGetValue(id, out var socio) ? socio : null;

    public void Guardar(Socio socio) => _socios[socio.Id] = socio;
}
