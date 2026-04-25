namespace IssueTrackerApi.DTOs;

public record ProjectResponseDto(
    int Id,
    string Name,
    DateTime CreatedAt
);