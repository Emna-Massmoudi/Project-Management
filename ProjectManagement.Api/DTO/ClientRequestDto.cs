namespace ProjectManagement.Api.DTO
{
    public class ClientRequestDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public int ClientId { get; set; }

        public AuthUserDto? Client { get; set; }
    }
}
