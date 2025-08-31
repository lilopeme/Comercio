using Comercio.Models;
using System.ComponentModel.DataAnnotations;

namespace Comercio.Dtos
{
    public class LogAEATEnteroDto
    {
        public int LogId { get; set; }
        public int FacturaId { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string EstadoEnvio { get; set; }
        public string MensajeRespuesta { get; set; }
        public string CodigoRespuesta { get; set; }
    }
}
