namespace Blog.Api.Entities;

public sealed class Post
{
    public required string Content { get; set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public Guid Id { get; private set; }
    public required string Title { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}