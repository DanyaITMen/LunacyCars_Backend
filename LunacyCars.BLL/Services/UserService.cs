using AutoMapper;
using LunacyCars.BLL.DTOs;
using LunacyCars.BLL.Interfaces;
using LunacyCars.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LunacyCars.BLL.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<UserProfileDto> GetProfileAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("Користувача не знайдено.");

            return _mapper.Map<UserProfileDto>(user);
        }

        public async Task UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) throw new KeyNotFoundException("Користувача не знайдено");

            user.Name = dto.Name;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
        }

        public async Task ToggleFavoriteAsync(int userId, int carId)
        {
            var user = await _unitOfWork.Users.GetFirstOrDefaultAsync(u => u.Id == userId, u => u.FavoriteCars);
            var car = await _unitOfWork.Cars.GetByIdAsync(carId);

            if (user == null || car == null) throw new System.Exception("Дані не знайдено");

            var existingFavorite = user.FavoriteCars.FirstOrDefault(c => c.Id == carId);

            if (existingFavorite != null)
                user.FavoriteCars.Remove(existingFavorite); // Видаляємо лайк
            else
                user.FavoriteCars.Add(car); // Ставимо лайк

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpgradeToPremiumAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) throw new Exception("Користувача не знайдено");

            user.IsPremium = true;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
        }

        // ── ДОДАНО: Метод для отримання всіх користувачів (з підрахунком оголошень) ──
        public async Task<IEnumerable<UserProfileDto>> GetAllUsersAsync()
        {
            // Include(u => u.Cars) потрібен, щоб ми могли порахувати машини кожного юзера
            var users = await _unitOfWork.Users.GetAllAsync(u => u.Cars);

            return users.Select(u => new UserProfileDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role.ToString(), // <── ОСЬ ТУТ ВИПРАВЛЕННЯ: додали .ToString()
                IsPremium = u.IsPremium,
                CarsCount = u.Cars != null ? u.Cars.Count : 0 // Рахуємо авто для таблиці адміна
            }).ToList();
        }

        // ── ДОДАНО: Метод для скасування преміуму ──
        public async Task RevokePremiumAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) throw new Exception("Користувача не знайдено");

            user.IsPremium = false;

            _unitOfWork.Users.Update(user);
            await _unitOfWork.CompleteAsync();
        }
    }
}