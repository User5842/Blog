namespace Blog.Api.Contracts;

public sealed record PostResponse
{
    public required string Content { get; init; }
    public required DateTimeOffset CreatedAt { get; init; }
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public DateTimeOffset? UpdatedAt { get; init; }
}