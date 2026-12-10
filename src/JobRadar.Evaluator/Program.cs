using JobRadar.Contracts;
using JobRadar.Evaluator;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IOfferEvaluator, StubOfferEvaluator>();

var app = builder.Build();
var version = app.Configuration["APP_VERSION"] ?? "dev";

app.MapGet("/health", () => new { status = "ok", service = "evaluator", version });

app.MapPost("/evaluate", (JobOffer offer, IOfferEvaluator evaluator, CancellationToken ct) =>
    evaluator.EvaluateAsync(offer, ct));

app.Run();
