using Microsoft.AspNetCore.Mvc; 
using IssueTrackerApi.DTOs;         

using IssueTrackerApi.Services;


[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CreateCommentDto dto)
    {

        var comment = await _commentService.AddComment(dto);
        return CreatedAtAction(nameof(GetByIssue), new { issueId = dto.IssueId }, comment);
    }

    [HttpGet("byissue/{issueId}")]
    public async Task<IActionResult> GetByIssue(int issueId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var comments = await _commentService.GetCommentsByIssue(issueId, page, pageSize);

        var result = new
        {
            comments = comments.Items,    // غيرت من items لـ comments
            totalCount = comments.TotalCount,
            pageIndex = comments.PageIndex,
            pageSize = comments.PageSize,
            totalPages = comments.TotalPages,
            hasPreviousPage = comments.HasPreviousPage,
            hasNextPage = comments.HasNextPage
        };

        return Ok(result);
    }
}