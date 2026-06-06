    using AutoMapper;
    using LunacyCars.BLL.DTOs;
    using LunacyCars.BLL.Interfaces;
    using LunacyCars.Core.Entities;
    using LunacyCars.Core.Interfaces;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;

    namespace LunacyCars.BLL.Services
    {
        public class CarService : ICarService
        {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IMapper _mapper;

            public CarService(IUnitOfWork unitOfWork, IMapper mapper)
            {
                _unitOfWork = unitOfWork;
                _mapper = mapper;
            }

            public async Task<IEnumerable<CarDto>> GetAllCarsAsync(CarFilterDto? filter = null)
            {
                IEnumerable<Car> cars;

                if (filter != null && (filter.Make != null || filter.MinPrice.HasValue || filter.MaxPrice.HasValue || filter.MinYear.HasValue || filter.MaxYear.HasValue || filter.FavoritedByUserId.HasValue))
                {
                    var coreFilter = new LunacyCars.Core.Entities.CarFilterParams
                    {
                        Make = filter.Make,
                        MinPrice = filter.MinPrice,
                        MaxPrice = filter.MaxPrice,
                        MinYear = filter.MinYear,
                        MaxYear = filter.MaxYear,
                        FavoritedByUserId = filter.FavoritedByUserId
                    };
                    cars = await _unitOfWork.Cars.GetFilteredCarsAsync(coreFilter);
                }
                else
                {
                    cars = await _unitOfWork.Cars.GetAllAsync(c => c.Images, c => c.User);
                }

                // ── ДОДАНО: Сортування ТОП-видачі (Premium завжди зверху) ──
                cars = cars
                    .OrderByDescending(c => c.User != null && c.User.IsPremium)
                    .ThenByDescending(c => c.Id);

                return _mapper.Map<IEnumerable<CarDto>>(cars);
            }

            public async Task<CarDto?> GetCarByIdAsync(int id)
            {
                var car = await _unitOfWork.Cars.GetFirstOrDefaultAsync(c => c.Id == id, c => c.Images, c => c.User);

                if (car != null)
                {
                    // ── ДОДАНО: Інкремент лічильника переглядів ──
                    car.ViewsCount++;
                    _unitOfWork.Cars.Update(car);
                    await _unitOfWork.CompleteAsync();
                }

                return _mapper.Map<CarDto>(car);
            }

            public async Task<CarDto> AddCarAsync(CarCreateDto dto, int userId)
            {
                // ── ДОДАНО: Перевірка Premium-лімітів ──
                var user = await _unitOfWork.Users.GetByIdAsync(userId);
                if (user == null) throw new System.Exception("Користувача не знайдено");

                if (!user.IsPremium)
                {
                    // Рахуємо скільки авто вже є у юзера
                    var userCarsFilter = new LunacyCars.Core.Entities.CarFilterParams { UserId = userId };
                    var existingCars = await _unitOfWork.Cars.GetFilteredCarsAsync(userCarsFilter);

                    if (existingCars.Count() >= 5)
                    {
                        throw new System.Exception("Досягнуто ліміт безкоштовних оголошень (макс. 5). Придбайте Premium для безліміту!");
                    }
                }

                var car = _mapper.Map<Car>(dto);
                car.UserId = userId;

                await _unitOfWork.Cars.AddAsync(car);
                await _unitOfWork.CompleteAsync();

                return _mapper.Map<CarDto>(car);
            }

            public async Task UpdateCarAsync(int id, CarUpdateDto dto, int userId, string userRole)
            {
                var car = await _unitOfWork.Cars.GetByIdAsync(id);
                if (car == null) throw new System.Exception("Авто не знайдено");

                if (car.UserId != userId && userRole != "Admin")
                    throw new System.UnauthorizedAccessException("Ви не можете редагувати чуже оголошення!");

                _mapper.Map(dto, car);
                car.UpdatedAt = System.DateTime.UtcNow;

                _unitOfWork.Cars.Update(car);
                await _unitOfWork.CompleteAsync();
            }

            public async Task DeleteCarAsync(int id, int userId, string userRole)
            {
                var car = await _unitOfWork.Cars.GetByIdAsync(id);
                if (car == null) throw new System.Exception("Авто не знайдено");

                if (car.UserId != userId && userRole != "Admin")
                    throw new System.UnauthorizedAccessException("Ви не можете видалити чуже оголошення!");

                _unitOfWork.Cars.Delete(car);
                await _unitOfWork.CompleteAsync();
            }

            public async Task<IEnumerable<CarDto>> GetCarsByUserIdAsync(int userId)
            {
                var coreFilter = new LunacyCars.Core.Entities.CarFilterParams
                {
                    UserId = userId
                };

                var cars = await _unitOfWork.Cars.GetFilteredCarsAsync(coreFilter);
                return _mapper.Map<IEnumerable<CarDto>>(cars);
            }
        }
    }