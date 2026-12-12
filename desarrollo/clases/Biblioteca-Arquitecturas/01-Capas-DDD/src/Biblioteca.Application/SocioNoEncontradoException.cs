namespace Biblioteca.Application;

public class SocioNoEncontradoException : Exception
{
    public SocioNoEncontradoException(Guid socioId) : base($"No existe el socio {socioId}.") { }
}
