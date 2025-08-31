using Comercio.Dtos;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IClienteService
{
    Task<IEnumerable<ClienteEnteroDto>> GetAllClientesAsync();
    Task<ClienteEnteroDto> GetClienteByIdAsync(int id);
    Task<ClienteEnteroDto> CreateClienteAsync(ClienteEnteroDto clienteDto);
    Task<bool> UpdateClienteAsync(int id, ClienteEnteroDto clienteDto);
    Task<bool> DeleteClienteAsync(int id);
}
