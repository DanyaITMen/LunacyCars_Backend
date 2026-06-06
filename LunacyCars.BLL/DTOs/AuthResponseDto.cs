namespace LunacyCars.BLL.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty; // Сам рядок JWT токена
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // User або Admin
    }
}