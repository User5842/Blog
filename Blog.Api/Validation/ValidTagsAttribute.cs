using System.ComponentModel.DataAnnotations;

namespace Blog.Api.Validation;

public sealed class ValidTagsAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not IReadOnlyList<string> tags)
        {
            return false;
        }

        var tagHashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        return !tags.Any(tag =>
        {
            var normalizedTag = tag.Trim();

            if (string.IsNullOrWhiteSpace(normalizedTag) || normalizedTag.Length > 50)
            {
                return true;
            }

            var tagAdded = tagHashSet.Add(normalizedTag);

            return !tagAdded;
        });
    }
}