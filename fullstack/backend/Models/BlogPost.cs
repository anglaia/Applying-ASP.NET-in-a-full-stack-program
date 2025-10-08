using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace BlogApi.Models;

public record BlogPost
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; init; }

    [BsonElement("title")]
    public string Title { get; init; } = null!;

    [BsonElement("content")]
    public string Content { get; init; } = null!;

    [BsonElement("author")]
    public string Author { get; init; } = null!;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    [BsonElement("updatedAt")]
    public DateTime UpdatedAt { get; init; } = DateTime.UtcNow;
} 