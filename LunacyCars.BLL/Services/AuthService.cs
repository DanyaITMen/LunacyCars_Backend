using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using LunacyCars.BLL.DTOs;
using LunacyCars.BLL.Interfaces;
using LunacyCars.Core.Entities;
using LunacyCars.Core.Enums;
using LunacyCars.Core.Interfaces;

namespace LunacyCars.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config; // Щоб дістати секретний ключ з appsettings.json

        public AuthService(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            // 1. Перевіряємо, чи немає вже такого email
            var existingUser = await _unitOfWork.Users.GetFirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser != null)
                throw new Exception("Користувач з таким Email вже існує!"); // Наш Middleware це перехопить

            // 2. Створюємо юзера і хешуємо пароль
            var user = new User
            {
                Name = dto.Name,
                IsDealership = dto.IsDealership,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Магія хешування
                Role = UserRole.User // За замовчуванням всі звичайні юзери
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.CompleteAsync();

            // 3. Генеруємо токен і повертаємо
            var token = GenerateJwtToken(user);
            return new AuthResponseDto { Token = token, Email = user.Email, Name = user.Name, Role = user.Role.ToString() };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            // 1. Шукаємо юзера
            var user = await _unitOfWork.Users.GetFirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
                throw new Exception("Невірний Email або пароль!");

            // 2. Перевіряємо хеш пароля
            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                throw new Exception("Невірний Email або пароль!");

            if (user.IsBlocked) throw new UnauthorizedAccessException("Акаунт заблоковано.");

            // 3. Усе ок - видаємо токен
            var token = GenerateJwtToken(user);
            return new AuthResponseDto { Token = token, Email = user.Email, Name = user.Name, Role = user.Role.ToString() };
        }

        // Приватний метод для створення самого токена
        private string GenerateJwtToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // "Корисне навантаження" токена (інформація, яку ми туди зашиваємо)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(double.Parse(_config["Jwt:ExpireDays"]!)),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}