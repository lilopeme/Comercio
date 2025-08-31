using AutoMapper;
using Comercio.Data;
using Comercio.Dtos;
using Comercio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Comercio.Services
{
    public class FacturaDetalleService : IFacturaDetalleService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FacturaDetalleService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FacturaDetalleDto>> ObtenerPorFacturaIdAsync(int facturaId)
        {
            var detalles = await _context.FacturaDetalles
                .Where(d => d.FacturaId == facturaId)
                .Include(d => d.Producto)
                .ToListAsync();

            return _mapper.Map<IEnumerable<FacturaDetalleDto>>(detalles);
        }

        public async Task<FacturaDetalleDto> CrearAsync(FacturaDetalleDto dto)
        {
            var detalle = _mapper.Map<FacturaDetalle>(dto);
            _context.FacturaDetalles.Add(detalle);
            await _context.SaveChangesAsync();
            return _mapper.Map<FacturaDetalleDto>(detalle);
        }
    }
}
