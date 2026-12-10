using JobRadar.Api;
using JobRadar.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<OfferStore>();
builder.Services.AddHttpClient<EvaluatorClient>(http =>
{
    var baseUrl = builder.Configuration["Evaluator:BaseUrl"]
                  ?? throw new InvalidOperationException("Missing configuration: Evaluator:BaseUrl");
    http.BaseAddress = new Uri(baseUrl);
    http.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();
var version = app.Configuration["APP_VERSION"] ?? "dev";

app.MapGet("/health", () => new { status = "ok", service = "api", version });

app.MapGet("/offers", (OfferStore store) => store.All());

app.MapPost("/offers", async (JobOffer offer, OfferStore store, EvaluatorClient evaluator,
    ILogger<Program> logger, CancellationToken ct) =>
{
    if (store.TryGet(offer, out var existing))
        return Results.Ok(existing);

    Evaluation? evaluation = null;
    try
    {
        evaluation = await evaluator.EvaluateAsync(offer, ct);
    }
    catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
    {
        // Keep the offer even if the evaluator is down; it can be re-evaluated later.
        logger.LogWarning(ex, "Evaluation failed for {Source}/{ExternalId}", offer.Source, offer.ExternalId);
    }

    var stored = new StoredOffer(offer, evaluation);
    store.Save(stored);
    return Results.Created($"/offers/{offer.Source}/{offer.ExternalId}", stored);
});

app.Run();
