using ProjectManagement.Blazor.DTO;
using System.Net.Http.Json;

namespace ProjectManagement.Blazor.Services;

public class ProjectService
{
    private readonly HttpClient _http;

    public ProjectService(HttpClient http)
    {
        _http = http;
    }

    public Task<List<ProjectDto>?> GetAll() =>
        _http.GetFromJsonAsync<List<ProjectDto>>("api/Project");

    public Task<ProjectDto?> GetById(int id) =>
        _http.GetFromJsonAsync<ProjectDto>($"api/Project/{id}");

    public async Task<bool> Create(ProjectDto project)
    {
        var resp = await _http.PostAsJsonAsync("api/Project", project);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> Update(ProjectDto project)
    {
        var resp = await _http.PutAsJsonAsync($"api/Project/{project.Id}", project);
        return resp.IsSuccessStatusCode;
    }

    // ✅ SUPPRESSION PROPRE AVEC MESSAGE MÉTIER
    public async Task<(bool success, string? error)> Delete(int id)
    {
        var response = await _http.DeleteAsync($"api/Project/{id}");

        if (response.IsSuccessStatusCode)
            return (true, null);

        var error = await response.Content.ReadAsStringAsync();
        return (false, error);
    }
    public async Task<(bool success, string? error)> DeleteProject(int id)
    {
        var response = await _http.DeleteAsync($"api/Project/{id}");

        if (response.IsSuccessStatusCode)
            return (true, null);

        var content = await response.Content.ReadAsStringAsync();
        return (false, content);
    }

}
