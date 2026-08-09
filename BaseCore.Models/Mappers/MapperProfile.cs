using AutoMapper;
using BaseCore.Models.DALs.ProductDAL;
using BaseCore.Models.DTOs.Products;
using BaseCore.Models.DTOs.Products.Res;
namespace BaseCore.Models.Mappers
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {

            CreateMap<GetListProductDAL, GetListProductRes>();
            CreateMap<GetProductDetailDAL, GetListProductRes>();
        }
    }
}
