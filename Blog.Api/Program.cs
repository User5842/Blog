using System.Net;

using Blog.Api.Contracts;
using Blog.Api.Entities;
using Blog.Api.Extensions;

using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var posts = new Dictionary<int, Post>();

app.MapGet("/posts/{id}", Results<Ok<PostResponse>, ProblemHttpResult> (int id) => !posts.TryGetValue(id, out var post)
        ? TypedResults.Problem(new ProblemDetails
        {
            Detail = $"Post {id} cannot be found.",
            Instance = $"/posts/{id}",
            Status = (int)HttpStatusCode.NotFound,
            Title = "Post not found",
            Type = "http://localhost/problems/post-not-found"
        })
        : TypedResults.Ok(post.ToPostResponse()));

app.MapPost("/posts", (PostRequest request) =>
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