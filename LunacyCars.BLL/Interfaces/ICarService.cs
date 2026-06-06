using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Interfaces
{
    public interface ICarService
    {
        Task<IEnumerable<CarDto>> GetAllCarsAsync(CarFilterDto? filter = null);
        Task<CarDto?> GetCarByIdAsync(int id);
        Task<CarDto> AddCarAsync(CarCreateDto dto, int userId);

        // ОНОВЛЕНО: Додано параметр userRole
        Task UpdateCarAsync(int id, CarUpdateDto dto, int userId, string userRole);
        Task DeleteCarAsync(int id, int userId, string userRole);

        Task<IEnumerable<CarDto>> GetCarsByUserIdAsync(int userId);
    }
}