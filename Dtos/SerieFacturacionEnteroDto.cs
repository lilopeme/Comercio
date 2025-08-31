using System.ComponentModel.DataAnnotations;

namespace Comercio.Dtos
{
    public class SerieFacturacionEnteroDto
    {
        public int SerieId { get; set; }
        public string NombreSerie { get; set; }
        public int UltimoNumero { get; set; }
        public string Prefijo { get; set; }
    }
}
