using ProjectManagement.Blazor.DTO;
using System.Net.Http.Json;

namespace ProjectManagement.Blazor.Services
{
    public class UserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http)
        {
            _http = http;
        }

        public Task<List<AuthUserDto>?> GetAllUsers() =>
            _http.GetFromJsonAsync<List<AuthUserDto>>("api/users");

        public Task<AuthUserDto?> GetById(int id) =>
            _http.GetFromJsonAsync<AuthUserDto>($"api/users/{id}");

        public async Task<bool> Create(AdminCreateUserDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/users", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Update(AdminUpdateUserDto dto)
        {
            var response = await _http.PutAsJsonAsync($"api/users/{dto.Id}", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
