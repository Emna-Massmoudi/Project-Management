using metier;
using ProjectManagement.Blazor.DTO;
using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace ProjectManagement.Blazor.Services
{
    public class TaskService
    {
        private readonly HttpClient _http;
        private readonly AuthService _auth;

        public TaskService(HttpClient http, AuthService auth)
        {
            _http = http;
            _auth = auth;
        }

        // ===============================
        // ADMIN — récupérer toutes les tâches
        // ===============================
        public async Task<List<TaskDto>?> GetAll()
        {
            return await _http.GetFromJsonAsync<List<TaskDto>>("api/task");
        }

        // ===============================
        // ADMIN — récupérer une tâche par ID
        // ===============================
        public async Task<TaskDto?> GetById(int id)
        {
            return await _http.GetFromJsonAsync<TaskDto>($"api/task/{id}");
        }

        // ===============================
        // ADMIN — créer une tâche
        // ===============================
        public async Task<bool> Create(TaskDto dto)
        {
            var response = await _http.PostAsJsonAsync("api/task", dto);
            return response.IsSuccessStatusCode;
        }

        // ===============================
        // ADMIN — modifier une tâche
        // ===============================
        public async Task<bool> Update(TaskDto dto)
        {
            var response = await _http.PutAsJsonAsync(
                $"api/task/{dto.Id}",
                dto
            );

            return response.IsSuccessStatusCode;
        }


        // ===============================
        // ADMIN — supprimer une tâche
        // ===============================
        public async Task<bool> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/task/{id}");
            return response.IsSuccessStatusCode;
        }

        // ===============================
        // ADMIN / CLIENT — tâches par projet
        // ===============================
        public async Task<List<TaskDto>?> GetByProject(int projectId)
        {
            return await _http.GetFromJsonAsync<List<TaskDto>>(
                $"api/task/project/{projectId}");
        }

        // ===============================
        // COLLABORATOR — ses propres tâches
        // ===============================
        public async Task<List<TaskDto>?> GetMyTasks()
        {
            return await _http.GetFromJsonAsync<List<TaskDto>>("api/task/me");
        }
        private async Task AddAuthHeader()
        {
            var token = await _auth.GetToken();

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
        // ===============================
        // COLLAB / ADMIN — changer le statut
        // ===============================
        public async Task UpdateStatus(int taskId, TaskState status)
        {
            await AddAuthHeader();

            await _http.PutAsJsonAsync(
                "api/task/update-status",
                new { TaskId = taskId, Status = status }
            );
        }


        // ===============================
        // CLIENT — progression globale projet
        // ===============================
        public async Task<int> GetProjectProgress(int projectId)
        {
            return await _http.GetFromJsonAsync<int>(
                $"api/task/project/{projectId}/progress"
            );
        }
    }
}
