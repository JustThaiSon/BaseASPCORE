using FluentValidation;
using BaseCore.Helpers.Utils;

namespace BaseCore.Models.DTOs.Products.Req
{
    public class UpdateProductReq : CreateProductReq
    {
        public long ProductID { get; set; }
    }

    public class UpdateProductReqValidator : AbstractValidator<UpdateProductReq>
    {
        public UpdateProductReqValidator()
        {
            Include(new CreateProductReqValidator());
            RuleFor(_ => _.ProductID).GreaterThanZero();
        }
    }
}
