namespace Blog.Api.Contracts;

public sealed record PostRequest
{
    public required string Author { get; init; }
    public required string Content { get; init; }
    public string? Description { get; init; }
    public IReadOnlyList<string> Tags { get; init; } = [];
    public required string Title { get; init; }
}