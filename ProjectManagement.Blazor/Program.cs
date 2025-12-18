using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ProjectManagement.Blazor.Services;
using System.Net.Http.Headers;

namespace ProjectManagement.Blazor
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddBlazoredLocalStorage();

            // HttpClient partagé pour toute l’app
            builder.Services.AddScoped<HttpClient>(sp =>
            {
                var client = new HttpClient { BaseAddress = new Uri("https://localhost:7189/") };

                return client;
            });

            // Services
            builder.Services.AddScoped<AuthService>();
            builder.Services.AddScoped<UserService>();
            builder.Services.AddScoped<ClientRequestService>();
            builder.Services.AddScoped<ProjectService>();
            builder.Services.AddScoped<TaskService>();
            builder.Services.AddScoped<TaskCommentService>();


            var host = builder.Build();

            // Charger token au démarrage
            var storage = host.Services.GetRequiredService<ILocalStorageService>();
            var token = await storage.GetItemAsync<string>("token");

            if (!string.IsNullOrEmpty(token))
            {
                var http = host.Services.GetRequiredService<HttpClient>();
                http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            await host.RunAsync();

        }
    }
}
