using BaseCore.Models.DTOs.Products;
using BaseCore.Models.Models;
using ProductListDal = BaseCore.Models.DALs.ProductDAL.GetListProductDAL;

namespace BaseCore.Models.DAOs.Interfaces;

public interface IProductDao
{
    List<ProductListDal> GetAll(int currentPage, int recordPerPage, out int totalRecord, out int res);
    ProductStoreResult? GetById(long productId, out int respon);
    void CreateProduct(Product product, out long productId, out int respon);
    void UpdateProduct(Product product, out int respon);
    void DeleteProduct(long productId, out int respon);
}
