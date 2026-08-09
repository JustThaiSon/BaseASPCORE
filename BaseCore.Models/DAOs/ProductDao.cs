using BaseCore.Helpers.HandleDatabase;
using BaseCore.Models.DAOs.Interfaces;
using BaseCore.Models.DTOs.Products;
using BaseCore.Models.Models;
using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using System.Data;
using BaseCore.Helpers.Utils;
using ProductListDal = BaseCore.Models.DALs.ProductDAL.GetListProductDAL;
using BaseCore.Models.DALs.ProductDAL;

namespace BaseCore.Models.DAOs;

public sealed class ProductDao : IProductDao
{
    private const int SuccessCode = 200;
    private const int ServerErrorCode = -500;
    private readonly string _connectionString;

    public ProductDao(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");
    }

    public List<ProductListDal> GetAll(int currentPage, int recordPerPage, out int totalRecord, out int res)
    {
        PostgreSqlDbHelper? db = null;
        totalRecord = 0;
        res = ServerErrorCode;
        try
        {
            var pars = new NpgsqlParameter[4];
            pars[0] = new NpgsqlParameter("p_current_page", currentPage);
            pars[1] = new NpgsqlParameter("p_record_per_page", recordPerPage);
            pars[2] = new NpgsqlParameter("TotalRecord", NpgsqlDbType.Integer) { Direction = ParameterDirection.Output };
            pars[3] = new NpgsqlParameter("ResCode", NpgsqlDbType.Integer) { Direction = ParameterDirection.Output };

            db = new PostgreSqlDbHelper(_connectionString);
            var result = db.GetListSP<ProductListDal>("sp_product_get_all", pars);

            totalRecord = ConvertUtil.ToInt(pars[2].Value);
            res = ConvertUtil.ToInt(pars[3].Value);
            return result;
        }
        catch
        {
            throw;
        }
        finally
        {
            if (db != null)
                db.Dispose();
        }
    }

    public GetProductDetailDAL? GetById(long productId, out int respon)
    {
        PostgreSqlDbHelper? db = null;
        respon = ServerErrorCode;
        try
        {
            var pars = new NpgsqlParameter[2];
            pars[0] = new NpgsqlParameter("p_product_id", productId);
            pars[1] = new NpgsqlParameter("ResCode", NpgsqlDbType.Integer)
            {
                Direction = ParameterDirection.Output
            };

            db = new PostgreSqlDbHelper(_connectionString);
            var result = db.GetInstanceSP<GetProductDetailDAL>("public.sp_product_get_by_id", pars);
            respon = ConvertUtil.ToInt(pars[1].Value);
            return result;
        }
        catch
        {
            throw;
        }
        finally
        {
            if (db != null)
                db.Dispose();
        }
    }

    public void CreateProduct(Product product, out long productId, out int respon)
    {
        PostgreSqlDbHelper? db = null;
        productId = 0;
        respon = ServerErrorCode;
        try
        {
            var pars = new NpgsqlParameter[7];
            pars[0] = new NpgsqlParameter("p_product_name", product.ProductName);
            pars[1] = new NpgsqlParameter("p_description", (object?)product.Description ?? DBNull.Value);
            pars[2] = new NpgsqlParameter("p_price", product.Price);
            pars[3] = new NpgsqlParameter("p_quantity", product.Quantity);
            pars[4] = new NpgsqlParameter("p_status", product.Status);
            pars[5] = new NpgsqlParameter("ProductID", NpgsqlDbType.Bigint)
            {
                Direction = ParameterDirection.Output
            };
            pars[6] = new NpgsqlParameter("ResCode", NpgsqlDbType.Integer)
            {
                Direction = ParameterDirection.Output
            };

            db = new PostgreSqlDbHelper(_connectionString);
            db.GetInstanceSP<ProductMutationDAL>("public.sp_product_create", pars);

            productId = ConvertUtil.ToLong(pars[5].Value);
            respon = ConvertUtil.ToInt(pars[6].Value);
        }
        catch
        {
            throw;
        }
        finally
        {
            if (db != null)
                db.Dispose();
        }
    }

    public void UpdateProduct(Product product, out int respon)
    {
        PostgreSqlDbHelper? db = null;
        respon = ServerErrorCode;
        try
        {
            var pars = new NpgsqlParameter[7];
            pars[0] = new NpgsqlParameter("p_product_id", product.ProductID);
            pars[1] = new NpgsqlParameter("p_product_name", product.ProductName);
            pars[2] = new NpgsqlParameter("p_description", (object?)product.Description ?? DBNull.Value);
            pars[3] = new NpgsqlParameter("p_price", product.Price);
            pars[4] = new NpgsqlParameter("p_quantity", product.Quantity);
            pars[5] = new NpgsqlParameter("p_status", product.Status);
            pars[6] = new NpgsqlParameter("ResCode", NpgsqlDbType.Integer)
            {
                Direction = ParameterDirection.Output
            };

            db = new PostgreSqlDbHelper(_connectionString);
            db.GetInstanceSP<ProductMutationDAL>("public.sp_product_update", pars);
            respon = ConvertUtil.ToInt(pars[6].Value);
        }
        catch
        {
            throw;
        }
        finally
        {
            if (db != null)
                db.Dispose();
        }
    }

    public void DeleteProduct(long productId, out int respon)
    {
        PostgreSqlDbHelper? db = null;
        respon = ServerErrorCode;
        try
        {
            var pars = new NpgsqlParameter[2];
            pars[0] = new NpgsqlParameter("p_product_id", productId);
            pars[1] = new NpgsqlParameter("ResCode", NpgsqlDbType.Integer)
            {
                Direction = ParameterDirection.Output
            };

            db = new PostgreSqlDbHelper(_connectionString);
            db.GetInstanceSP<ProductMutationDAL>("public.sp_product_delete", pars);
            respon = ConvertUtil.ToInt(pars[1].Value);
        }
        catch
        {
            throw;
        }
        finally
        {
            if (db != null)
                db.Dispose();
        }
    }
}
