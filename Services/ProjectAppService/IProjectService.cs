using IssueTrackerApi.DTOs;
using IssueTrackerApi.Models;

namespace IssueTrackerApi.Interfaces;

public interface IProjectService
{
    Task<List<Project>> GetAllProjectsByName(string? name);
    Task<Project> GetProjectById(int id);
    Task<Project> CreateProject(CreateProjectDto projectDto);
}