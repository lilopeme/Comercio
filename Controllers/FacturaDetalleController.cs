using Comercio.Dtos;

namespace Comercio.Controllers
{
    using global::Comercio.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace Comercio.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class FacturaDetalleController : ControllerBase
        {
            private readonly IFacturaDetalleService _detalleService;

            public FacturaDetalleController(IFacturaDetalleService detalleService)
            {
                _detalleService = detalleService;
            }

            [HttpGet("factura/{facturaId}")]
            public async Task<IActionResult> GetPorFactura(int facturaId)
            {
                var detalles = await _detalleService.ObtenerPorFacturaIdAsync(facturaId);
                return Ok(detalles);
            }

            [HttpPost]
            public async Task<IActionResult> Post([FromBody] FacturaDetalleDto dto)
            {
                var creado = await _detalleService.CrearAsync(dto);
                return Ok(creado);
            }
        }
    }
}
