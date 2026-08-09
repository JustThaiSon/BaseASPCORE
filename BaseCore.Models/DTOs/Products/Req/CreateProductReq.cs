using FluentValidation;
using BaseCore.Helpers.Utils;

namespace BaseCore.Models.DTOs.Products.Req
{
    public class CreateProductReq
    {
        public string ProductName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public bool Status { get; set; } = true;
    }
    public class CreateProductReqValidator : AbstractValidator<CreateProductReq>
    {
        public CreateProductReqValidator()
        {
            RuleFor(_ => _.ProductName)
                .NotNullOrEmpty()
                .MaxLength(200);

            RuleFor(_ => _.Description)
                .MaxLength(1000);

            RuleFor(_ => _.Price)
                .GreaterThanZero();

            RuleFor(_ => _.Quantity)
                .NotNegative();
        }
    }
}
