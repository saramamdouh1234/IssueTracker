using IssueTrackerApi.Interfaces;
using IssueTrackerApi.Models;
using IssueTrackerApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IssueTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _projectService;

        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }


        [HttpPost]

        public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto projectDto)
        {
            if (string.IsNullOrWhiteSpace(projectDto.Name))
                return BadRequest(new { Error = "Project Name is required" });

            var createdProject = await _projectService.CreateProject(projectDto);

            var responseDto = new ProjectResponseDto(
                createdProject.id,
                createdProject.Name,
                createdProject.CreatedAt
            );

            return CreatedAtAction(nameof(GetProjectById), new { id = responseDto.Id }, responseDto);
        }



        [HttpGet]
        [Authorize]

        public async Task<IActionResult> GetAllProjectsByName([FromQuery] string? name)
        {
            var projects = await _projectService.GetAllProjectsByName(name);

            var projectsDto = projects.Select(p => new ProjectResponseDto(
                p.id,
                p.Name,
                p.CreatedAt
            ));

            return Ok(projectsDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProjectById(int id)
        {
            var project = await _projectService.GetProjectById(id);
            if (project == null)
                return NotFound(new { Error = "Project not found" });

            var responseDto = new ProjectResponseDto(
                project.id,
                project.Name,
                project.CreatedAt
            );

            return Ok(responseDto);
        }
    }
    
}
