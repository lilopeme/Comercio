using Comercio.Models;
using System;
using System.Collections.Generic;

namespace Comercio.Dtos
{
    public class FacturaDetalleDto
    {
        public int FacturaId { get; set; }
        public string NumeroFactura { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }
        public decimal Subtotal { get; set; }
        public decimal IVA { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; }
        public string MetodoPago { get; set; }
        public DateTime? FechaPago { get; set; }

        
    }
}
