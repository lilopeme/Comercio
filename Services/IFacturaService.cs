using Comercio.Dtos;

namespace Comercio.Services
{
    public interface IFacturaService
    {
        Task<IEnumerable<FacturaEnteraDto>> ObtenerTodasAsync();
        Task<FacturaEnteraDto> ObtenerPorIdAsync(int id);
        Task<FacturaEnteraDto> CrearAsync(FacturaEnteraDto dto);
        Task<bool> ActualizarAsync(int id, FacturaEnteraDto dto);
        Task<bool> EliminarAsync(int id);


    }
}
