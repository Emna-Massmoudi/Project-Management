using Blazored.LocalStorage;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ProjectManagement.Blazor.DTO;

namespace ProjectManagement.Blazor.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;

        // 🔥 Événement pour rafraîchir automatiquement NavMenu
        public event Action? OnAuthStateChanged;
        private void NotifyAuthChanged() => OnAuthStateChanged?.Invoke();

        public AuthService(HttpClient http, ILocalStorageService localStorage)
        {
            _http = http;
            _localStorage = localStorage;
        }

        // 🔐 LOGIN
        public async Task<bool> Login(string email, string password)
        {
            var payload = new { email, password };

            var response = await _http.PostAsJsonAsync("api/account/login", payload);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (result == null || result.User == null)
                return false;

            // 🔥 Sauvegarde LocalStorage
            await _localStorage.SetItemAsync("token", result.Token);
            await _localStorage.SetItemAsync("role", result.User.Role);
            await _localStorage.SetItemAsync("fullName", result.User.FullName);
            await _localStorage.SetItemAsync("userId", result.User.Id);

            // 🔥 Déclenche la mise à jour du menu
            NotifyAuthChanged();

            // Ajout automatique du token pour les appels API
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", result.Token);

            return true;
        }

        // 🧑‍💻 REGISTER (par défaut → Client)
        public async Task<bool> Register(string fullName, string email, string password)
        {
            var payload = new
            {
                fullName,
                email,
                password,
                role = "Client"
            };

            var response = await _http.PostAsJsonAsync("api/account/register", payload);
            return response.IsSuccessStatusCode;
        }


        // 🚪 LOGOUT
        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("token");
            await _localStorage.RemoveItemAsync("role");
            await _localStorage.RemoveItemAsync("fullName");
            await _localStorage.RemoveItemAsync("userId");

            _http.DefaultRequestHeaders.Authorization = null;

            // 🔥 Notifie Blazor qu’on s'est déconnecté
            NotifyAuthChanged();
        }

        // 📌 GETTERS
        public async Task<string?> GetToken() =>
            await _localStorage.GetItemAsync<string>("token");

        public async Task<string?> GetRole() =>
            await _localStorage.GetItemAsync<string>("role");

        public async Task<string?> GetFullName() =>
            await _localStorage.GetItemAsync<string>("fullName");

        public async Task<int?> GetUserId()
        {
            return await _localStorage.GetItemAsync<int?>("userId");
        }

    }

    // Réponse envoyée par /login
    public class LoginResponse
    {
        public string Token { get; set; }
        public AuthUserDto User { get; set; }
    }
}
