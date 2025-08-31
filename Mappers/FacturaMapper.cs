using Comercio.Dtos;
using Comercio.Models;
using System.Linq;

namespace Comercio.Mappers
{
    public static class FacturaMapper
    {
        /// <summary>
        /// Convierte un DTO de factura a un modelo de dominio Factura.
        /// </summary>
        public static Factura ToFacturaModel(FacturaEnteraDto dto)
        {
            if (dto == null) return null;

            return new Factura
            {
                FacturaId = dto.FacturaId,
                NumeroFactura = dto.NumeroFactura,
                Fecha = dto.Fecha,
                ClienteId = dto.ClienteId,
                Subtotal = dto.Subtotal,
                IVA = dto.IVA,
                Total = dto.Total,
                Estado = dto.Estado,
                MetodoPago = dto.MetodoPago,
                FechaPago = dto.FechaPago,
                Detalles = dto.Detalles?.Select(d => new FacturaDetalle
                {
                    FacturaId = d.FacturaId,
                    // Como tu DTO no tiene ProductoId ni TotalLinea, podrías inicializar valores por defecto
                    ProductoId = 0,
                    Cantidad = 0,
                    PrecioUnitario = 0,
                    IVA = 0,
                    TotalLinea = 0
                }).ToList()
            };
        }

        /// <summary>
        /// Convierte un modelo de dominio Factura a DTO.
        /// </summary>
        public static FacturaEnteraDto ToDto(Factura factura)
        {
            if (factura == null) return null;

            return new FacturaEnteraDto
            {
                FacturaId = factura.FacturaId,
                NumeroFactura = factura.NumeroFactura,
                Fecha = factura.Fecha,
                ClienteId = factura.ClienteId,
                Subtotal = factura.Subtotal,
                IVA = factura.IVA,
                Total = factura.Total,
                Estado = factura.Estado,
                MetodoPago = factura.MetodoPago,
                FechaPago = factura.FechaPago,
                Detalles = factura.Detalles?.Select(d => new FacturaDetalleDto
                {
                    FacturaId = d.FacturaId,
                    NumeroFactura = factura.NumeroFactura,
                    Fecha = factura.Fecha,
                    ClienteId = factura.ClienteId,
                    Subtotal = factura.Subtotal,
                    IVA = factura.IVA,
                    Total = factura.Total,
                    Estado = factura.Estado,
                    MetodoPago = factura.MetodoPago,
                    FechaPago = factura.FechaPago
                }).ToList()
            };
        }
    }
}
