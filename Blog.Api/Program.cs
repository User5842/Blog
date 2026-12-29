using System.Net;
using System.Net.Mime;

using Blog.Api.Contracts;
using Blog.Api.Entities;
using Blog.Api.Extensions;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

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

var posts = new Dictionary<int, Post>();

var postsGroup = app.MapGroup("/posts").WithTags("Posts");

postsGroup.MapGet("/{id}", Results<Ok<PostResponse>, ProblemHttpResult> (int id) => !posts.TryGetValue(id, out var post)
        ? TypedResults.Problem(new ProblemDetails
        {
            Detail = $"Post {id} cannot be found.",
            Instance = $"/posts/{id}",
            Status = (int)HttpStatusCode.NotFound,
            Title = "Post not found",
            Type = "http://localhost/problems/post-not-found"
        })
        : TypedResults.Ok(post.ToPostResponse())).ProducesProblem(404);

postsGroup.MapPost("/", (PostRequest request) =>
{
    var post = new Post
    {
        Author = request.Author,
        Content = request.Content,
        Description = request.Description,
        Id = Random.Shared.Next(),
        Published = DateOnly.FromDateTime(DateTime.Now),
        Tags = [.. request.Tags],
        Title = request.Title
    };

    posts.Add(post.Id, post);

    return TypedResults.Created(
        $"/posts/{post.Id}",
        post.ToPostResponse()
    );
});

await app.RunAsync();