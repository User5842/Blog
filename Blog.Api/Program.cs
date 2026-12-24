using Blog.Api.Contracts;
using OpenAI.Responses;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

var apiKey = builder.Configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException("OpenAI API key is missing.");

builder.Services.AddHealthChecks();

builder.Services.AddSingleton(new ResponsesClient(apiKey));

var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGet("/summary", async (ResponsesClient client) =>
{
    var blogArticle = """
    Vimm’s Lair has been on the internet since 1997. For nearly three decades, it’s been one of the oldest and most well-known repositories for video game ROMs. While the site has faced ongoing legal threats and takedown removals from Nintendo, Sega, and others, it’s never been in complete chaos before like it was this week when a seemingly vibe-coded malware attack left users infected with viruses that required them to do a deep clean on their computers and password managers.

    The hack reportedly happened on December 21 and seeded the site’s trove of ROMs with an .EXE file disguised as a .ZIP file. Moderators for Vimm’s Lair say it’s now been confirmed that a generative AI agent was used in the attack. The malware was apparently a variant of MopsStealer, which steals information and also includes a Remote Access Trojan that can be used by an attacker to take control of someone’s computer.

    The specifics of how the attack worked are much more technical. Cybersecurity researchers Andrew Northern and Mark Ellzey posted a very thorough account of how the breach appears to have occurred on their blog.
    """;

    var responseOptions = new CreateResponseOptions
    {
        Model = "gpt-5.4-mini-2026-03-17"
    };

    var developerMessage = """
        Summarize the supplied article.
        Use no more than three sentences.
        Maintain a neutral, professional tone.
        Preserve factual accuracy.
        Avoid introducing information absent from the article.
        Return only the summary.
    """;

    responseOptions.InputItems.Add(
        ResponseItem.CreateDeveloperMessageItem(developerMessage)
    );
    responseOptions.InputItems.Add(
        ResponseItem.CreateUserMessageItem(blogArticle)
    );

    var stopwatch = Stopwatch.StartNew();

    var response = await client.CreateResponseAsync(responseOptions);

    stopwatch.Stop();

    var inputTokenCount = response.Value.Usage.InputTokenCount;
    var outputTokenCount = response.Value.Usage.OutputTokenCount;
    var totalTokenCount = response.Value.Usage.TotalTokenCount;

    var outputText = response.Value.GetOutputText();

    var translationOptions = new CreateResponseOptions
    {
        Model = "gpt-5.4-mini-2026-03-17"
    };

    var translationDeveloperMessage = """
        Translate text into the requested language.
        Preserve the original meaning.
        Maintain the original tone.
        Avoid introducing additional information.
        Return only the translated text.
    """;

    translationOptions.InputItems.Add(
        ResponseItem.CreateDeveloperMessageItem(translationDeveloperMessage)
    );
    translationOptions.InputItems.Add(
        ResponseItem.CreateAssistantMessageItem(outputText)
    );
    translationOptions.InputItems.Add(
        ResponseItem.CreateUserMessageItem("Translate the previous summary into Spanish.")
    );

    var translationResponse = await client.CreateResponseAsync(translationOptions);

    var translationText = translationResponse.Value.GetOutputText();

    return TypedResults.Ok(
        new SummaryResponse
        {
            Summary = outputText,
            Translation = translationText,
            Usage = new UsageResponse
            {
                InputTokens = inputTokenCount,
                OutputTokens = outputTokenCount,
                TotalTokens = totalTokenCount
            },
            LatencyMs = stopwatch.ElapsedMilliseconds
        }
    );
});

app.Run();
