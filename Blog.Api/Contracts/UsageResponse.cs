namespace Blog.Api.Contracts;

public sealed record UsageResponse
{
    public required int InputTokens { get; init; }
    public required int OutputTokens { get; init; }
    public required int TotalTokens { get; init; }
}