using AutoMapper;
using Comercio.Data;
using Comercio.Dtos;
using Comercio.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class ClienteService : IClienteService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ClienteService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ClienteEnteroDto>> GetAllClientesAsync()
    {
        var clientes = await _context.Clientes.ToListAsync();
        return _mapper.Map<IEnumerable<ClienteEnteroDto>>(clientes);
    }

    public async Task<ClienteEnteroDto> GetClienteByIdAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        return _mapper.Map<ClienteEnteroDto>(cliente);
    }

    public async Task<ClienteEnteroDto> CreateClienteAsync(ClienteEnteroDto clienteDto)
    {
        var cliente = _mapper.Map<Cliente>(clienteDto);
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
        return _mapper.Map<ClienteEnteroDto>(cliente);
    }

    public async Task<bool> UpdateClienteAsync(int id, ClienteEnteroDto clienteDto)
    {
        if (id != clienteDto.ClienteId)
            return false;

        var clienteExistente = await _context.Clientes.FindAsync(id);
        if (clienteExistente == null) return false;

        _mapper.Map(clienteDto, clienteExistente);

        _context.Clientes.Update(clienteExistente);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteClienteAsync(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null) return false;

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return true;
    }
}
