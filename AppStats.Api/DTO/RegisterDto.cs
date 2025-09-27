namespace AppStats.Api.DTOs
{
    public class RegisterDto
    {
        public string Emri { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime Datelindja { get; set; }
        public string Password { get; set; }
        public string Roli { get; set; } // "Admin" or "User"
    }
}
