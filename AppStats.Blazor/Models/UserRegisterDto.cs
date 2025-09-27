namespace AppStats.Client.Models
{
    public class UserRegisterDto
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Emri { get; set; }
        public DateTime Datelindja { get; set; }
        public string Roli { get; set; }
    }
}
