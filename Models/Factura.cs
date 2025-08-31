using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Comercio.Models
{
    public class Factura
    {
        [Key]
        public int FacturaId { get; set; }

        [Required]
        [StringLength(50)]
        public string NumeroFactura { get; set; }

        public DateTime Fecha { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [ForeignKey("ClienteId")]
        public Cliente Cliente { get; set; }

        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }

        public string Estado { get; set; }  // Emitida, Pagada, Cancelada
        public string MetodoPago { get; set; }
        public DateTime? FechaPago { get; set; }

        public ICollection<FacturaDetalle> Detalles { get; set; }
    }
}
