using FluentValidation;
using BaseCore.Helpers.Utils;

namespace BaseCore.Models.DTOs.Products.Req
{
    public class ProductIdReq
    {
        public long ProductID { get; set; }
    }

    public class ProductIdReqValidator : AbstractValidator<ProductIdReq>
    {
        public ProductIdReqValidator()
        {
            RuleFor(_ => _.ProductID).GreaterThanZero();
        }
    }
}
