namespace Biblioteca.Domain;

/// <summary>Entidad dentro del agregado Socio.</summary>
public class Prestamo
{
    public Guid Id { get; }
    public Guid EjemplarId { get; }
    public DateTime FechaPrestamo { get; }
    public DateTime Vence { get; }
    public bool Devuelto { get; private set; }
    public bool EstaActivo => !Devuelto;

    public Prestamo(Guid id, Guid ejemplarId, DateTime fechaPrestamo, DateTime vence)
    {
        Id = id;
        EjemplarId = ejemplarId;
        FechaPrestamo = fechaPrestamo;
        Vence = vence;
    }

    public void Devolver() => Devuelto = true;
}
