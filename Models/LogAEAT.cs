using System.ComponentModel.DataAnnotations;

namespace Comercio.Models
{
    public class LogAEAT
    {
        [Key]
        public int LogId { get; set; }
        public int FacturaId { get; set; }
        public Factura Factura { get; set; }
        public DateTime FechaEnvio { get; set; }
        public string EstadoEnvio { get; set; }
        public string MensajeRespuesta { get; set; }
        public string CodigoRespuesta { get; set; }
    }
}
