namespace Biblioteca.Domain;

public class SocioConMultaException : ReglaDeNegocioException
{
    public SocioConMultaException(Guid socioId, decimal multa)
        : base($"El socio {socioId} tiene una multa pendiente de {multa:0.00} y no puede pedir préstamos.") { }
}
