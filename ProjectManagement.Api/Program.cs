using API.Data;
using metier;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProjectManagement.Api.Repositories;
using System.Text;

namespace ProjectManagement.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers
            builder.Services.AddControllers()
    .AddJsonOptions(o =>
        o.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles);


            // Nouveau système OpenAPI (.NET 8/9)
            builder.Services.AddOpenApi();

            // DbContext
            var cnx = builder.Configuration.GetConnectionString("cnx");
            builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(cnx));

            // Repositories
            builder.Services.AddScoped<IClientRequestRepository, ClientRequestRepository>();
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ITaskCommentRepository, TaskCommentRepository>();


            // JWT
            var key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"]!);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(o =>
                {
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        IssuerSigningKey = new SymmetricSecurityKey

        (System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"])),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            builder.Services.AddAuthorization();

            // Swagger + JWT Support
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Entrez votre token JWT"
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            // CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowBlazor",
                    builder =>
                    {
                        builder.WithOrigins("https://localhost:7288")
                               .AllowAnyHeader()
                               .AllowAnyMethod();
                    });
            });


            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

                // Vérifier si l'admin existe déjà
                var adminExists = context.Users.Any(u => u.Role == "Admin");

                if (!adminExists)
                {
                    var admin = new User
                    {
                        FullName = "admin",
                        Email = "admin@test.com",
                        PasswordHash = "123456", 
                        Role = "Admin"
                    };

                    context.Users.Add(admin);
                    context.SaveChanges();
                }
            }


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseCors("AllowBlazor");

            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
