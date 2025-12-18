using ProjectManagement.Blazor.DTO;

namespace ProjectManagement.Blazor.DTO
{
    public class AuthUserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}
public class LoginResponse
{
    public string Token { get; set; }
    public AuthUserDto User { get; set; }
}
