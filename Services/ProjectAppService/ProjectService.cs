using IssueTrackerApi.Data;
using IssueTrackerApi.DTOs;
using IssueTrackerApi.Interfaces;
using IssueTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueTrackerApi.Services;

public class ProjectService(ApiDbContext db) : IProjectService
{
  public async Task<Project> CreateProject(CreateProjectDto projectDto)
{
    var project = new Project
    {
        Name = projectDto.Name,
        CreatedAt = DateTime.UtcNow
    };

    db.Projects.Add(project);
    await db.SaveChangesAsync();
    return project;
}


    public async Task<List<Project>> GetAllProjectsByName(string? name)
    {
        var query = db.Projects.AsQueryable();

        query = query.Where(project => string.IsNullOrWhiteSpace(name)
        || project.Name.ToLower().Contains(name.Trim().ToLower()));
    
        return await query.ToListAsync();
    }

    public async Task<Project> GetProjectById(int id)
    {
        return await db.Projects.FindAsync(id);
    }
}