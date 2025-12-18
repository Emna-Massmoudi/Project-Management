namespace ProjectManagement.Blazor.DTO
{
    public class AdminCreateUserDto
    {
        public string FullName { get; set; } 
        public string Email { get; set; } 
        public string Password { get; set; } 
        public string Role { get; set; }  // "Admin", "Client", "Collaborator"
    }

}
