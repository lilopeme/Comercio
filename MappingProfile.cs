using AutoMapper;
using Comercio.Dtos;
using Comercio.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Cliente, ClienteEnteroDto>().ReverseMap();
        CreateMap<Factura, FacturaEnteraDto>().ReverseMap();
        CreateMap<FacturaDetalle, FacturaDetalleDto>().ReverseMap();
        CreateMap<Producto, ProductoEnteroDto>().ReverseMap();
    }
}
