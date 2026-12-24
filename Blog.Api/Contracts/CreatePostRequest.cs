namespace Blog.Api.Contracts;

public sealed record CreatePostRequest
{
    public required string Content { get; init; }
    public required string Title { get; init; }
}