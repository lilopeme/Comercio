using System.ComponentModel.DataAnnotations;

namespace Comercio.Models
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(20)]
        public string NIF { get; set; }

        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string Pais { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string Telefono { get; set; }

        // Relación: un cliente tiene muchas facturas
        public ICollection<Factura> Facturas { get; set; }
    }
}