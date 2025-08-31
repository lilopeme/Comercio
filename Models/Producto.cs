using System.ComponentModel.DataAnnotations;

namespace Comercio.Models
{
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public decimal Precio { get; set; }

        [Required]
        public decimal TipoIVA { get; set; }  

        public string CodigoInterno { get; set; }
    }
}
