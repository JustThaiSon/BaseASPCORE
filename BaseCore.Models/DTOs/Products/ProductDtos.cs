using System.ComponentModel.DataAnnotations;

namespace BaseCore.Models.DTOs.Products;

public sealed class ProductDto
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

public class CreateProductDto
{
    [Required, StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    public bool Status { get; set; } = true;
}

public sealed class UpdateProductDto : CreateProductDto;

public sealed class ProductStoreResult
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

public sealed class ProductMutationResult
{
    public long? ProductID { get; set; }
    public int ResCode { get; set; }
}
