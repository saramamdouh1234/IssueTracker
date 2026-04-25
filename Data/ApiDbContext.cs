using IssueTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerApi.Data;

public class   ApiDbContext(DbContextOptions<ApiDbContext> options) : DbContext(options)
{
    public DbSet<Project> Projects { get; set; }
    public DbSet<Issue> Issues { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Issue>()
            .HasIndex(i => new { i.ProjectId, i.Title })
            .IsUnique();


        modelBuilder.Entity<Issue>()
           .HasIndex(i => i.Title)
           .HasMethod("gin")
           .HasOperators("gin_trgm_ops");

        modelBuilder.Entity<Issue>()
            .Property(e => e.Status)
            .HasConversion<string>();

        modelBuilder.Entity<Issue>()
            .Property(e => e.Priority)
            .HasConversion<string>();
    }
}