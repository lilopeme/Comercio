using System.ComponentModel.DataAnnotations;

namespace Comercio.Models
{
    public class SerieFacturacion
    {
        [Key]
        public int SerieId { get; set; }

        public string NombreSerie { get; set; }
        public int UltimoNumero { get; set; }
        public string Prefijo { get; set; }
    }
}
