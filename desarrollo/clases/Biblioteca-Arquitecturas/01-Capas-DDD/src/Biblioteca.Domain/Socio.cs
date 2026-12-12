namespace Biblioteca.Domain;

/// <summary>Raíz del agregado. Aquí viven las reglas de la biblioteca.</summary>
public class Socio
{
    private const int MaximoDePrestamosActivos = 3;
    private const int PlazoEnDias = 7;

    private readonly List<Prestamo> _prestamos = new();

    public Guid Id { get; }
    public string Nombre { get; }
    public decimal MultaPendiente { get; private set; }
    public IEnumerable<Prestamo> PrestamosActivos => _prestamos.Where(p => p.EstaActivo);

    public Socio(Guid id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    // R1: máximo 3 préstamos activos. R2: plazo de 7 días. R3: con multa pendiente no se presta.
    public Prestamo Prestar(Guid ejemplarId, DateTime ahora)
    {
        if (MultaPendiente > 0)
            throw new SocioConMultaException(Id, MultaPendiente);

        if (PrestamosActivos.Count() >= MaximoDePrestamosActivos)
            throw new LimiteDePrestamosException(Id, MaximoDePrestamosActivos);

        var prestamo = new Prestamo(Guid.NewGuid(), ejemplarId, ahora, ahora.AddDays(PlazoEnDias));
        _prestamos.Add(prestamo);
        return prestamo;
    }

    public void AplicarMulta(decimal monto)
    {
        if (monto <= 0)
            throw new ArgumentException("La multa debe ser mayor que cero.", nameof(monto));

        MultaPendiente += monto;
    }
}
