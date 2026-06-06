using FluentValidation;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Validators
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ім'я є обов'язковим.")
                .Length(2, 50).WithMessage("Ім'я має містити від 2 до 50 символів.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email є обов'язковим.")
                .EmailAddress().WithMessage("Невірний формат Email.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Пароль є обов'язковим.")
                .MinimumLength(6).WithMessage("Пароль має містити щонайменше 6 символів (бажано з цифрами та спецсимволами).");
        }
    }
}