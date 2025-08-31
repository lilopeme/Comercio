using System.ComponentModel.DataAnnotations;

namespace Comercio.Dtos
{
    public class ClienteEnteroDto
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string NIF { get; set; }
        public string Direccion { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string Pais { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
    }
}
