using Comercio.Dtos;

namespace Comercio.Services
{
    public interface IFacturaDetalleService
    {
        Task<IEnumerable<FacturaDetalleDto>> ObtenerPorFacturaIdAsync(int facturaId);
        Task<FacturaDetalleDto> CrearAsync(FacturaDetalleDto dto);
    }
}
