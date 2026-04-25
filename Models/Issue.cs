using System.ComponentModel.DataAnnotations;
using IssueTrackerApi.Enums;

namespace IssueTrackerApi.Models
{
public class Issue
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    public IssueStatus Status { get; set; } 
    public IssuePriority Priority { get; set; } 
    [EmailAddress]
    public string? AssigneeEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
     public Project? Project { get; set; }
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
}

}