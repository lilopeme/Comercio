using Comercio.Dtos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var clientes = await _clienteService.GetAllClientesAsync();
        return Ok(clientes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var cliente = await _clienteService.GetClienteByIdAsync(id);
        if (cliente == null) return NotFound();
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClienteEnteroDto clienteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var clienteCreado = await _clienteService.CreateClienteAsync(clienteDto);
        return CreatedAtAction(nameof(GetById), new { id = clienteCreado.ClienteId }, clienteCreado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] ClienteEnteroDto clienteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var resultado = await _clienteService.UpdateClienteAsync(id, clienteDto);
        if (!resultado) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var resultado = await _clienteService.DeleteClienteAsync(id);
        if (!resultado) return NotFound();

        return NoContent();
    }
}
