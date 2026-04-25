using IssueTrackerApi.Data;
using IssueTrackerApi.DTOs;
using IssueTrackerApi.Models;
using Microsoft.EntityFrameworkCore;

public class CommentService : ICommentService
{
    private readonly ApiDbContext _db;
    public CommentService(ApiDbContext db) { _db = db; }


    public async Task<Comment> AddComment(CreateCommentDto dto)
    {
        var comment = new Comment
        {
            IssueId = dto.IssueId,
            AuthorEmail = dto.AuthorEmail,
            Body = dto.Body,
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();


        return comment;
    }


    public async Task<PaginatedList<CreateCommentDto>> GetCommentsByIssue(int issueId, int pageNumber, int pageSize)
    {
        var query = _db.Comments
            .Where(c => c.IssueId == issueId)
            .OrderByDescending(c => c.CreatedAt);

        var count = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CreateCommentDto
            {
                Id = c.Id,
                IssueId = c.IssueId,
                AuthorEmail = c.AuthorEmail,
                Body = c.Body,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return new PaginatedList<CreateCommentDto>(items, count, pageNumber, pageSize);
    }

}