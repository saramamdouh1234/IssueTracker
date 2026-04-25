using IssueTrackerApi.Enums;

public class IssueQueryParams
{
    public IssueStatus? Status { get; set; }
    public IssuePriority? Priority { get; set; }
    public string? AssigneeEmail { get; set; }
    public string? SortBy { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}