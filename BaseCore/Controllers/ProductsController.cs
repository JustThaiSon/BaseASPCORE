using BaseCore.Helpers.Utils;
using BaseCore.Models.DTOs.Products.Res;
using BaseCore.Models.DTOs.Products.Req;
using BaseCore.Services.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BaseCore.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<CommonResponse<GetListProductPagingRes>> GetAll(
        [FromQuery] int currentPage = 1,
        [FromQuery] int recordPerPage = 20) =>
        await _productService.GetAllAsync(currentPage, recordPerPage);

    [HttpPost]
    public async Task<CommonResponse<CreateProductRes>> Create(
        [FromBody] CreateProductReq model) =>
        await _productService.Create(model);

    [HttpGet("detail")]
    public async Task<CommonResponse<GetListProductRes?>> GetById(
        [FromQuery] ProductIdReq model) =>
        await _productService.GetById(model);

    [HttpPost("update")]
    public async Task<CommonResponse<bool>> Update(
        [FromBody] UpdateProductReq model) =>
        await _productService.Update(model);

    [HttpPost("deleteeeeeeeeeeeeee")]
    public async Task<CommonResponse<bool>> Delete(
        [FromBody] ProductIdReq model) =>
        await _productService.Delete(model);
}
