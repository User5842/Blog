using Blog.Api.Contracts;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/posts/{id}", (int id) =>
{
    var post = new PostResponse
    {
        Author = "Rafael Negron",
        Content = "This is sample content",
        Description = "This is a sample description",
        Id = 1,
        Published = DateOnly.FromDateTime(DateTime.Now),
        Tags = ["general"],
        Title = "This is a sample title"
    };

    return TypedResults.Ok(post);
});

await app.RunAsync();