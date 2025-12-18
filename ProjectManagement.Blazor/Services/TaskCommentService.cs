using ProjectManagement.Blazor.DTO;
using ProjectManagement.Blazor.Services;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class TaskCommentService
{
    private readonly HttpClient _http;
    private readonly AuthService _auth;

    public TaskCommentService(HttpClient http, AuthService auth)
    {
        _http = http;
        _auth = auth;
    }

    private async Task AddAuthHeader()
    {
        var token = await _auth.GetToken();

        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<TaskCommentDto>> GetByTask(int taskId)
    {
        await AddAuthHeader();

        return await _http.GetFromJsonAsync<List<TaskCommentDto>>(
            $"api/task-comments/task/{taskId}"
        ) ?? new();
    }

    public async Task Add(int taskId, string message)
    {
        await AddAuthHeader();

        await _http.PostAsJsonAsync("api/task-comments", new
        {
            TaskItemId = taskId,
            Message = message
        });
    }
}