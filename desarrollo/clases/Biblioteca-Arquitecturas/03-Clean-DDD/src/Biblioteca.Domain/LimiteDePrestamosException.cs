namespace Biblioteca.Domain;

public class LimiteDePrestamosException : ReglaDeNegocioException
{
    public LimiteDePrestamosException(Guid socioId, int maximo)
        : base($"El socio {socioId} ya tiene {maximo} préstamos activos.") { }
}
