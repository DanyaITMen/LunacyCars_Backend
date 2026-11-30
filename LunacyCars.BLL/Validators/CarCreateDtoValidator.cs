using FluentValidation;
using LunacyCars.BLL.DTOs;
using System;

namespace LunacyCars.BLL.Validators
{
    // Успадковуємося від AbstractValidator і вказуємо, який DTO перевіряємо
    public class CarCreateDtoValidator : AbstractValidator<CarCreateDto>
    {
        public CarCreateDtoValidator()
        {
            RuleFor(x => x.Make)
                .NotEmpty().WithMessage("Марка автомобіля є обов'язковою.")
                .MaximumLength(50).WithMessage("Марка не може бути довшою за 50 символів.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Модель автомобіля є обов'язковою.")
                .MaximumLength(50).WithMessage("Модель не може бути довшою за 50 символів.");

            RuleFor(x => x.Year)
                .InclusiveBetween(1886, DateTime.Now.Year + 1)
                .WithMessage($"Рік випуску має бути між 1886 і {DateTime.Now.Year + 1}.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Ціна має бути більшою за нуль.");

            RuleFor(x => x.LastServiceDate)
                .Must(date => !date.HasValue || date.Value <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Дата останнього ТО не може бути в майбутньому.");

            RuleFor(x => x.Mileage)
                .GreaterThanOrEqualTo(0).WithMessage("Пробіг не може бути від'ємним.");

            RuleFor(x => x.VinCode)
                .Length(17).When(x => !string.IsNullOrEmpty(x.VinCode))
                .WithMessage("VIN-код повинен містити рівно 17 символів.");

            // Логічна перевірка: якщо авто електричне, має бути вказаний запас ходу
            RuleFor(x => x.RangeKm)
                .NotNull().When(x => x.IsElectric == true)
                .WithMessage("Для електромобілів необхідно вказати запас ходу (RangeKm).")
                .GreaterThan(0).When(x => x.RangeKm.HasValue)
                .WithMessage("Запас ходу має бути більшим за нуль.");
        }
    }
}