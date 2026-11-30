namespace LunacyCars.BLL.DTOs
{
    public class RegisterDto
    {
        public bool IsDealership { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}