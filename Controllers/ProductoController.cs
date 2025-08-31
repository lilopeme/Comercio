using Comercio.Dtos;

namespace Comercio.Controllers
{

    using global::Comercio.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace Comercio.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class ProductoController : ControllerBase
        {
            private readonly IProductoService _productoService;

            public ProductoController(IProductoService productoService)
            {
                _productoService = productoService;
            }

            [HttpGet]
            public async Task<IActionResult> Get()
            {
                var productos = await _productoService.ObtenerTodosAsync();
                return Ok(productos);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                var producto = await _productoService.ObtenerPorIdAsync(id);
                return producto == null ? NotFound() : Ok(producto);
            }

            [HttpPost]
            public async Task<IActionResult> Post([FromBody] ProductoEnteroDto dto)
            {
                var nuevo = await _productoService.CrearAsync(dto);
                return CreatedAtAction(nameof(Get), new { id = nuevo.ProductoId }, nuevo);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Put(int id, [FromBody] ProductoEnteroDto dto)
            {
                var actualizado = await _productoService.ActualizarAsync(id, dto);
                return actualizado ? NoContent() : NotFound();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var eliminado = await _productoService.EliminarAsync(id);
                return eliminado ? NoContent() : NotFound();
            }
        }
    }

}
