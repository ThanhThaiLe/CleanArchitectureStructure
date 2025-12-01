using FluentValidation;

namespace CleanArchitectureStructure.Application.Features.Products.Commands.CreateProduct
{

    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.SKU).NotEmpty().Matches("^[A-Z0-9-]+$");
            RuleFor(x => x.Price).GreaterThan(0);
            RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
        }
    }
}
