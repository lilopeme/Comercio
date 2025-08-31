namespace Comercio.Dtos
{
    public class FacturaeValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errores { get; set; } = new();
    }
}
