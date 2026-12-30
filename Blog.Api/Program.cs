using System.Net;

using Blog.Api.Contracts;
using Blog.Api.Data;
using Blog.Api.Entities;
using Blog.Api.Extensions;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var blogConnectionString = builder.Configuration.GetConnectionString("BlogConnectionString");

if (string.IsNullOrWhiteSpace(blogConnectionString))
{
    throw new InvalidOperationException("BlogConnectionString is missing");
}

builder.Services.AddDbContext<BlogDbContext>(options => options.UseSqlite(blogConnectionString));
builder.Services.AddOpenApi();
builder.Services.AddValidation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Blog API");
    });
}

var postsGroup = app.MapGroup("/posts").WithTags("Posts");

postsGroup.MapGet("/{id}", async Task<Results<Ok<PostResponse>, ProblemHttpResult>> (
    int id,
    BlogDbContext db,
    CancellationToken cancellationToken
) =>
{
    var post = await db.Posts.FindAsync(id, cancellationToken);

    if (post is null)
    {
        return TypedResults.Problem(new ProblemDetails
        {
            Detail = $"Post {id} cannot be found.",
            Instance = $"/posts/{id}",
            Status = (int)HttpStatusCode.NotFound,
            Title = "Post not found",
            Type = "http://localhost/problems/post-not-found"
        });
    }

    return TypedResults.Ok(post.ToPostResponse());
}).ProducesProblem(404);

postsGroup.MapPost("/", async (
    PostRequest request,
    BlogDbContext db,
    CancellationToken cancellationToken
) =>
{
    var post = new Post
    {
        Author = request.Author,
        Content = request.Content,
        Description = request.Description,
        Published = DateOnly.FromDateTime(DateTime.Now),
        Tags = [.. request.Tags],
        Title = request.Title
    };

    var trackedPost = db.Posts.Add(post);
    await db.SaveChangesAsync(cancellationToken);

    return TypedResults.Created(
        $"/posts/{post.Id}",
        post.ToPostResponse()
    );
});

await app.RunAsync();