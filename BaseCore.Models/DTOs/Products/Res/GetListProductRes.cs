using BaseCore.Models.DTOs.CommonPagination;

namespace BaseCore.Models.DTOs.Products.Res
{

    public class GetListProductPagingRes : PaginationResDTO<GetListProductRes> { }
    public class GetListProductRes 
    {
        public long ProductID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

}
