using System.Collections.Generic;
using System.Threading.Tasks;
using LunacyCars.BLL.DTOs;

namespace LunacyCars.BLL.Interfaces
{
    public interface IUserService
    {
        Task<UserProfileDto> GetProfileAsync(int userId);

        Task UpdateProfileAsync(int userId, UpdateProfileDto dto);

        Task ToggleFavoriteAsync(int userId, int carId);

        Task UpgradeToPremiumAsync(int userId);

        // ── ДОДАНО ДЛЯ АДМІН-ПАНЕЛІ ──
        Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();
        Task RevokePremiumAsync(int userId);
    }
}