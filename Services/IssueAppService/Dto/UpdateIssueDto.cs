using IssueTrackerApi.Enums;

public class UpdateIssueDto
{
    public string? Title { get; set; }
    public IssueStatus? Status { get; set; }
    public IssuePriority? Priority { get; set; }
    public string? AssigneeEmail { get; set; }
}
