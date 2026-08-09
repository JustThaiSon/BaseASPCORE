using AutoMapper;
using BaseCore.Helpers.Utils;
using BaseCore.Models.DAOs.Interfaces;
using BaseCore.Models.DTOs.Products;
using BaseCore.Models.DTOs.Products.Res;
using BaseCore.Models.DTOs.Products.Req;
using BaseCore.Models.Models;
using BaseCore.Services.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace BaseCore.Services.Services;

public sealed class ProductService : IProductService
{
    private readonly IProductDao _productDao;
    private readonly IMapper _mapper;
    private readonly string _langCode;

    public ProductService(IProductDao productDao, IMapper mapper, IConfiguration configuration)
    {
        _productDao = productDao;
        _mapper = mapper;
        _langCode = configuration["ProjectSettings:LanguageCode"] ?? "vi";
    }

    public async Task<CommonResponse<GetListProductPagingRes>> GetAllAsync(
        int currentPage,
        int recordPerPage)
    {
        try
        {
            var res = new CommonResponse<GetListProductPagingRes>();
            var result = _productDao.GetAll(
                currentPage,
                recordPerPage,
                out int totalRecord,
                out int response);
            var resultMapper = _mapper.Map<List<GetListProductRes>>(result);

            res.ResponseCode = response;
            res.Message = ResourceUtil.GetMessage(response, _langCode);
            res.Data = new GetListProductPagingRes
            {
                Records = resultMapper,
                TotalRecord = totalRecord,
            };
            return res;
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse<CreateProductRes>> Create(CreateProductReq model)
    {
        try
        {
            var product = new Product
            {
                ProductName = model.ProductName,
                Description = model.Description,
                Price = model.Price,
                Quantity = model.Quantity,
                Status = model.Status
            };

            _productDao.CreateProduct(product, out long productId, out int response);

            var res = new CommonResponse<CreateProductRes>();
            res.ResponseCode = response;
            res.Message = ResourceUtil.GetMessage(response, _langCode);
            res.Data = new CreateProductRes
            {
                ProductID = productId
            };
            return res;
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse<GetListProductRes?>> GetById(ProductIdReq model)
    {
        try
        {
            var result = _productDao.GetById(model.ProductID, out int response);

            var res = new CommonResponse<GetListProductRes?>();
            res.ResponseCode = response;
            res.Message = ResourceUtil.GetMessage(response, _langCode);
            res.Data = _mapper.Map<GetListProductRes>(result);
            return res;
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse<bool>> Update(UpdateProductReq model)
    {
        try
        {
            var product = new Product
            {
                ProductID = model.ProductID,
                ProductName = model.ProductName,
                Description = model.Description,
                Price = model.Price,
                Quantity = model.Quantity,
                Status = model.Status
            };

            _productDao.UpdateProduct(product, out int response);

            var res = new CommonResponse<bool>();
            res.ResponseCode = response;
            res.Message = ResourceUtil.GetMessage(response, _langCode);
            res.Data = response == 200;
            return res;
        }
        catch
        {
            throw;
        }
    }

    public async Task<CommonResponse<bool>> Delete(ProductIdReq model)
    {
        try
        {
            _productDao.DeleteProduct(model.ProductID, out int response);

            var res = new CommonResponse<bool>();
            res.ResponseCode = response;
            res.Message = ResourceUtil.GetMessage(response, _langCode);
            res.Data = response == 200;
            return res;
        }
        catch
        {
            throw;
        }
    }
}
