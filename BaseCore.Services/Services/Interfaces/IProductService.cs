using BaseCore.Helpers.Utils;
using BaseCore.Models.DTOs.Products;
using BaseCore.Models.DTOs.Products.Res;
using BaseCore.Models.DTOs.Products.Req;

namespace BaseCore.Services.Services.Interfaces;

public interface IProductService
{
    Task<CommonResponse<GetListProductPagingRes>> GetAllAsync(int currentPage, int recordPerPage);
    Task<CommonResponse<CreateProductRes>> Create(CreateProductReq model);
    Task<CommonResponse<GetListProductRes?>> GetById(ProductIdReq model);
    Task<CommonResponse<bool>> Update(UpdateProductReq model);
    Task<CommonResponse<bool>> Delete(ProductIdReq model);
}
