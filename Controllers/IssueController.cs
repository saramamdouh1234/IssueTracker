using Microsoft.AspNetCore.Mvc;
using IssueTrackerApi.Interfaces;
using IssueTrackerApi.Models;
using IssueTrackerApi.DTOs;

[ApiController]
[Route("api/[controller]")]


public class IssuesController : ControllerBase
{
    private readonly IIssueService _issueService;
    public IssuesController(IIssueService issueService) { _issueService = issueService; }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateIssueDto createIssue)
    {

        var issue = await _issueService.CreateIssue(createIssue);
        return CreatedAtAction(nameof(GetById), new { id = issue.Id }, issue);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var project = await _issueService.GetIssueById(id);
        if (project == null) return NotFound();
        return Ok(project);
    }
     [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateIssueDto dto)
    {
        var updatedIssue = await _issueService.UpdateIssue(id, dto);

        if (updatedIssue == null)
            return NotFound();

        return Ok(updatedIssue);
    }
     [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetByProject(int projectId, [FromQuery] IssueQueryParams query)
    {
        var issues = await _issueService.GetIssuesByProject(projectId, query);
        return Ok(issues);
    }
}


