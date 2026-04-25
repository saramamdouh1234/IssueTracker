using IssueTrackerApi.Models;

public interface IIssueService
{
    Task<Issue> CreateIssue(CreateIssueDto createIssue);
    Task<Issue?> GetIssueById(int id);
    Task<Issue?> UpdateIssue(int id, UpdateIssueDto dto);
    Task<PaginatedList<Issue>> GetIssuesByProject(int projectId, IssueQueryParams queryParams);
}
