using Comercio.Dtos;
using Comercio.Mappers;


namespace Comercio.Controllers
{
    using global::Comercio.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace Comercio.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class FacturaController : ControllerBase
        {
            private readonly IFacturaService _facturaService;

            public FacturaController(IFacturaService facturaService)
            {
                _facturaService = facturaService;
            }

            [HttpGet]
            public async Task<IActionResult> Get()
            {
                var facturas = await _facturaService.ObtenerTodasAsync();
                return Ok(facturas);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                var factura = await _facturaService.ObtenerPorIdAsync(id);
                if (factura == null) return NotFound();
                return Ok(factura);
            }

            [HttpPost]
            public async Task<IActionResult> Post([FromBody] FacturaEnteraDto dto)
            {
                // 1. Crear la factura en la base de datos
                var nueva = await _facturaService.CrearAsync(dto);

                if (nueva == null)
                    return BadRequest("No se pudo crear la factura.");

                try
                {
                    // 2. Generar y firmar XML
                    var facturaeService = new FacturaeService();
                    facturaeService.GenerarYFirmar(FacturaMapper.ToFacturaModel(nueva));

                    // 3. (Opcional) Simular envío a Hacienda
                    // Por ejemplo, solo log o un flag de "Enviado = true"
                    Console.WriteLine($"Factura {nueva.FacturaId} generada y firmada correctamente.");

                    // 4. Devolver resultado exitoso
                    return CreatedAtAction(nameof(Get), new { id = nueva.FacturaId }, nueva);
                }
                catch (Exception ex)
                {
                    // Captura errores de validación o firma
                    // Podrías registrar el error en la base de datos también
                    return BadRequest(new
                    {
                        Mensaje = "Error al generar o firmar la factura.",
                        Detalle = ex.Message
                    });
                }
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Put(int id, [FromBody] FacturaEnteraDto dto)
            {
                var actualizado = await _facturaService.ActualizarAsync(id, dto);
                return actualizado ? NoContent() : NotFound();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var eliminado = await _facturaService.EliminarAsync(id);
                return eliminado ? NoContent() : NotFound();
            }
        }
    }
}
