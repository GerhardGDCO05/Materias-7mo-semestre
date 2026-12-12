namespace Biblioteca.UseCases.ConsultarPrestamos;

/// <summary>Puerto de SALIDA del caso de uso: el interactor le entrega el resultado al presentador.</summary>
public interface IConsultarPrestamosOutputPort
{
    void Presentar(IReadOnlyList<PrestamoActivoDto> prestamos);
    void SocioNoEncontrado(Guid socioId);
}
