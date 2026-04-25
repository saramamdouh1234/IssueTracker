namespace IssueTrackerApi.DTOs
{
    public class CreateCommentDto
    {
      public int Id { get; set; }
    public int IssueId { get; set; }
    public string AuthorEmail { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    
    }
}