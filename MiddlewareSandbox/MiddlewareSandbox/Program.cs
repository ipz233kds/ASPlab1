var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int requestCount = 0;

const string SERVER_API_KEY = "MySuperSecretKey123";


app.Use(async (context, next) =>
{
    Console.WriteLine($"[LOG] Отримано запит: {context.Request.Method} {context.Request.Path}");

    await next(context);
});

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey))
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("API Key was not provided.");

        return;
    }

    if (extractedApiKey != SERVER_API_KEY)
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Invalid API Key.");

        return;
    }

    await next(context);
});

app.Use(async (context, next) =>
{
    if (context.Request.Query.ContainsKey("custom"))
    {
        await context.Response.WriteAsync("You've hit a custom middleware!");

        return;
    }

    await next(context);
});

app.Run(async (context) =>
{
    requestCount++;

    await context.Response.WriteAsync($"The amount of processed requests is {requestCount}");
});

app.Run();