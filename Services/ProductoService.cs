using AutoMapper;
using Comercio.Data;
using Comercio.Dtos;
using Comercio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Comercio.Services
{
    public class ProductoService : IProductoService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ProductoService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductoEnteroDto>> ObtenerTodosAsync()
        {
            var productos = await _context.Productos.ToListAsync();
            return _mapper.Map<IEnumerable<ProductoEnteroDto>>(productos);
        }

        public async Task<ProductoEnteroDto> ObtenerPorIdAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            return _mapper.Map<ProductoEnteroDto>(producto);
        }

        public async Task<ProductoEnteroDto> CrearAsync(ProductoEnteroDto dto)
        {
            var producto = _mapper.Map<Producto>(dto);
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return _mapper.Map<ProductoEnteroDto>(producto);
        }

        public async Task<bool> ActualizarAsync(int id, ProductoEnteroDto dto)
        {
            if (id != dto.ProductoId)
                return false;

            var productoExistente = await _context.Productos.FindAsync(id);
            if (productoExistente == null) return false;

            _mapper.Map(dto, productoExistente);
            _context.Productos.Update(productoExistente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return false;

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}