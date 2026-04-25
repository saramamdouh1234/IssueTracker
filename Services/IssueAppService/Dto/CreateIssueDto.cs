using IssueTrackerApi.Enums;

public class CreateIssueDto
{
    public int ProjectId { get; set; }
    public string Title { get; set; } = null!;
    public IssueStatus Status { get; set; }
    public IssuePriority Priority { get; set; }
    public string? AssigneeEmail { get; set; }
}