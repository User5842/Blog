using Blog.Api.Contracts;
using Blog.Api.Entities;

namespace Blog.Api.Extensions;

public static class PostMappingExtensions
{
    extension(Post post)
    {
        public PostResponse ToPostResponse()
        {
            return new PostResponse
            {
                Author = post.Author,
                Content = post.Content,
                Description = post.Description,
                Id = post.Id,
                Published = post.Published,
                Tags = post.Tags,
                Title = post.Title
            };
        }
    }
}