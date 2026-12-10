using Airbox;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var client = new AirboxClient(Environment.GetEnvironmentVariable("AIRBOX_API_KEY"));

app.MapPost("/send-text", async () =>
{
    try
    {
        var data = await client.Messages.SendTextAsync(
            new SendTextParams
            {
                To = "+77011234567",
                Body = "Hello! Your order #1042 is ready, and you can pick it up today until 8 pm.",
                Channel = "whatsapp",
            },
            new RequestOptions { IdempotencyKey = "order-1042" });
        return Results.Ok(data);
    }
    catch (AirboxException error)
    {
        return Results.Problem(error.Message, statusCode: 502);
    }
});

app.MapPost("/webhooks", async (HttpRequest request, ILogger<Program> logger) =>
{
    var body = await new StreamReader(request.Body).ReadToEndAsync();
    var headers = request.Headers.Select(h => KeyValuePair.Create(h.Key, h.Value.ToString()));

    WebhookEvent webhook;

    try
    {
        webhook = Webhooks.Verify(body, headers);
    }
    catch (WebhookVerificationException)
    {
        return Results.BadRequest();
    }

    if (webhook is MessageReceivedEvent received)
    {
        logger.LogInformation("{From}: {Body}", received.Data.From, received.Data.Text?.Body);
    }

    return Results.Ok();
});

app.Run();
