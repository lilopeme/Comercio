using AutoMapper;
using Comercio.Data;
using Comercio.Dtos;
using Comercio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Comercio.Services
{
    public class FacturaService : IFacturaService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FacturaService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<FacturaEnteraDto>> ObtenerTodasAsync()
        {
            var facturas = await _context.Facturas.Include(f => f.Cliente).ToListAsync();
            return _mapper.Map<IEnumerable<FacturaEnteraDto>>(facturas);
        }

        public async Task<FacturaEnteraDto> ObtenerPorIdAsync(int id)
        {
            var factura = await _context.Facturas.Include(f => f.Cliente).FirstOrDefaultAsync(f => f.FacturaId == id);
            return _mapper.Map<FacturaEnteraDto>(factura);
        }

        public async Task<FacturaEnteraDto> CrearAsync(FacturaEnteraDto dto)
        {
            var factura = _mapper.Map<Factura>(dto);
            _context.Facturas.Add(factura);
            await _context.SaveChangesAsync();
            return _mapper.Map<FacturaEnteraDto>(factura);
        }

        public async Task<bool> ActualizarAsync(int id, FacturaEnteraDto dto)
        {
            if (id != dto.FacturaId)
                return false;

            var existente = await _context.Facturas.FindAsync(id);
            if (existente == null) return false;

            _mapper.Map(dto, existente);
            _context.Facturas.Update(existente);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var factura = await _context.Facturas.FindAsync(id);
            if (factura == null) return false;

            _context.Facturas.Remove(factura);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}