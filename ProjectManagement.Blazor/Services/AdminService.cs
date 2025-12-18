using ProjectManagement.Blazor.DTO;
using System.Net.Http.Json;

namespace ProjectManagement.Blazor.Services;

public class AdminService
{
    private readonly HttpClient _http;

    public AdminService(HttpClient http)
    {
        _http = http;
    }

    public async Task<AdminDashboardDto?> GetDashboard()
    {
        return await _http.GetFromJsonAsync<AdminDashboardDto>("api/admin/dashboard");
    }
}
