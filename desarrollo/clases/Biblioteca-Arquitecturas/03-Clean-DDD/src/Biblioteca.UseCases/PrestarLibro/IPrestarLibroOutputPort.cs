namespace Biblioteca.UseCases.PrestarLibro;

/// <summary>Puerto de SALIDA del caso de uso: un método por cada resultado posible.</summary>
public interface IPrestarLibroOutputPort
{
    void Prestado(PrestarLibroResponse response);
    void SocioNoEncontrado(Guid socioId);
    void ReglaDeNegocioRota(string mensaje);
}
