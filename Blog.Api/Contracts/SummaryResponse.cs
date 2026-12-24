namespace Blog.Api.Contracts;

public sealed record SummaryResponse
{
    public required long LatencyMs { get; init; }
    public required string Summary { get; init; }
    public required string Translation { get; init; }
    public required UsageResponse Usage { get; init; }
}