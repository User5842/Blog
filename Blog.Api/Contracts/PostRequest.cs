using System.ComponentModel.DataAnnotations;

using Blog.Api.Validation;

namespace Blog.Api.Contracts;

public sealed record PostRequest
{
    [Length(1, 150), Required]
    public required string Author { get; init; }

    [Length(1, 20000), Required]
    public required string Content { get; init; }

    [MaxLength(300)]
    public string? Description { get; init; }

    [Length(1, 10), ValidTags]
    public required IReadOnlyList<string> Tags { get; init; }

    [Length(1, 150), Required]
    public required string Title { get; init; }
}