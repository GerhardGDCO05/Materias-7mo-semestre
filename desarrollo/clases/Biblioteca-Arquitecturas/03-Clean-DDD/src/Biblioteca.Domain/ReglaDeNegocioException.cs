namespace Biblioteca.Domain;

/// <summary>Base de las excepciones que expresan una regla del negocio rota.</summary>
public abstract class ReglaDeNegocioException : Exception
{
    protected ReglaDeNegocioException(string mensaje) : base(mensaje) { }
}
