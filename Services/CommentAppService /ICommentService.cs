using IssueTrackerApi.DTOs;
using IssueTrackerApi.Models;

public interface ICommentService
{
    Task<Comment> AddComment(CreateCommentDto dto);
    Task<PaginatedList<CreateCommentDto>> GetCommentsByIssue(int issueId, int pageNumber, int pageSize);
}