using FluentValidation;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Validators
{
    public class OrderCreateDtoValidator : AbstractValidator<OrderCreateDto>
    {
        public OrderCreateDtoValidator()
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("Некоректний ID автомобіля.");

            RuleFor(x => x.Message)
                .NotEmpty().WithMessage("Повідомлення не може бути порожнім.")
                .MaximumLength(1000).WithMessage("Повідомлення занадто довге (максимум 1000 символів).");
        }
    }
}