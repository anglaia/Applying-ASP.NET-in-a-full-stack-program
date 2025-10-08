namespace BlogApi.Models;

public record BlogPost
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Content { get; init; }
    public required string Author { get; init; }
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
} 