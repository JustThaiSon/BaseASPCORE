namespace BaseCore.Models.DALs.ProductDAL;

public sealed class GetProductDetailDAL
{
    public long? ProductID { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public decimal? Price { get; set; }
    public int? Quantity { get; set; }
    public bool? Status { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int ResCode { get; set; }
}
