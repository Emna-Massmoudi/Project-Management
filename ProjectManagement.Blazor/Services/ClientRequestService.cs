using ProjectManagement.Blazor.DTO;
using System.Net.Http.Json;

namespace ProjectManagement.Blazor.Services;

public class ClientRequestService
{
    private readonly HttpClient _http;

    public ClientRequestService(HttpClient http)
    {
        _http = http;
    }

    public Task<bool> CreateRequest(CreateRequestDto dto) =>
        _http.PostAsJsonAsync("api/ClientRequest", dto)
             .ContinueWith(t => t.Result.IsSuccessStatusCode);

    public Task<List<ClientRequestDto>?> GetMyRequests(int clientId) =>
        _http.GetFromJsonAsync<List<ClientRequestDto>>($"api/ClientRequest/client/{clientId}");

    public Task<List<ClientRequestDto>?> GetPendingRequests() =>
        _http.GetFromJsonAsync<List<ClientRequestDto>>("api/ClientRequest/pending");

    public Task<bool> Accept(int id) =>
        _http.PutAsync($"api/ClientRequest/{id}/accept", null)
             .ContinueWith(t => t.Result.IsSuccessStatusCode);

    public Task<bool> Reject(int id) =>
        _http.PutAsync($"api/ClientRequest/{id}/reject", null)
             .ContinueWith(t => t.Result.IsSuccessStatusCode);
}
