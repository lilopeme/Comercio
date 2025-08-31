using Comercio.Dtos;

namespace Comercio.Services
{
    public interface IProductoService
    {
        Task<IEnumerable<ProductoEnteroDto>> ObtenerTodosAsync();
        Task<ProductoEnteroDto> ObtenerPorIdAsync(int id);
        Task<ProductoEnteroDto> CrearAsync(ProductoEnteroDto dto);
        Task<bool> ActualizarAsync(int id, ProductoEnteroDto dto);
        Task<bool> EliminarAsync(int id);
    }
}
