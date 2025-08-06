using FluentValidation;
using WebApplication1.Models.Dtos.Requests;

namespace WebApplication1.Models.Validators
{
    public class ProductRequestDtoValidator:AbstractValidator<ProductRequestDto>
    {
        public ProductRequestDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre del producto es obligatorio.")
                .Length(3, 100).WithMessage("El nombre del producto debe tener entre 3 y 100 caracteres.");
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("El precio del producto debe ser mayor que cero.");
            RuleFor(x => x.Category)
                .NotEmpty().WithMessage("La categoría del producto es obligatoria.")
                .Length(3, 50).WithMessage("La categoría del producto debe tener entre 3 y 50 caracteres.");
            RuleFor(x => x.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage("La cantidad del producto no puede ser negativa.");
        }
    }
}
