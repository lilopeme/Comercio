using System.ComponentModel.DataAnnotations;

namespace Comercio.Dtos
{
    public class ProductoEnteroDto
    {
        public int ProductoId { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public decimal TipoIVA { get; set; }
        public string CodigoInterno { get; set; }
    }
}
