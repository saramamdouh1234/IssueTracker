
using IssueTrackerApi.Data;
using IssueTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

public class IssueService : IIssueService
{
    private readonly ApiDbContext _db;
    public IssueService(ApiDbContext db) => _db = db;

    public async Task<Issue> CreateIssue(CreateIssueDto createIssue)
    {

        var issue = new Issue
        {
            ProjectId = createIssue.ProjectId,
            Title = createIssue.Title,
            Status = createIssue.Status,
            Priority = createIssue.Priority,
            AssigneeEmail = createIssue.AssigneeEmail,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Issues.Add(issue);
        await _db.SaveChangesAsync();

        return issue;
    }
   public async Task<Issue?> GetIssueById(int id)
{
    return await _db.Issues
                    .Include(i => i.Comments)
                    .FirstOrDefaultAsync(i => i.Id == id);
}
    public async Task<Issue?> UpdateIssue(int id, UpdateIssueDto dto)
{
    var issue = await _db.Issues.FindAsync(id);
    if (issue == null) return null;

    if (!string.IsNullOrEmpty(dto.Title))
        issue.Title = dto.Title;

    if (dto.Status.HasValue)
        issue.Status = dto.Status.Value;

    if (dto.Priority.HasValue)
        issue.Priority = dto.Priority.Value;

    if (!string.IsNullOrEmpty(dto.AssigneeEmail))
        issue.AssigneeEmail = dto.AssigneeEmail;

    issue.UpdatedAt = DateTime.UtcNow;

    await _db.SaveChangesAsync();

    return issue;
}

    public async Task<PaginatedList<Issue>> GetIssuesByProject(int projectId, IssueQueryParams queryParams)
    {
        var query = _db.Issues.Where(i => i.ProjectId == projectId);

        var count = await query.CountAsync();

        var items = await query
            .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .ToListAsync();

        return new PaginatedList<Issue>(items, count, queryParams.PageNumber, queryParams.PageSize);
    }

}

