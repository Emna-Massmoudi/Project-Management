using Microsoft.EntityFrameworkCore;
using metier;

namespace API.Data;

public class ApplicationContext : DbContext
{
    public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<ClientRequest> ClientRequests => Set<ClientRequest>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🔥 CONVERSION ENUM TaskState <-> STRING
        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Status)
            .HasConversion<string>();

        // Relation Client (User) -> ProjectsAsClient
        modelBuilder.Entity<Project>()
            .HasOne(p => p.Client)
            .WithMany(u => u.ProjectsAsClient)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relation AssignedUser (User) -> ProjectsAsCollaborator
        modelBuilder.Entity<Project>()
            .HasOne(p => p.AssignedUser)
            .WithMany(u => u.ProjectsAsCollaborator)
            .HasForeignKey(p => p.AssignedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TaskComment>()
            .HasOne(c => c.TaskItem)
            .WithMany(t => t.Comments)
            .HasForeignKey(c => c.TaskItemId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TaskComment>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
