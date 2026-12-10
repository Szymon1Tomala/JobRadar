using JobRadar.Evaluator;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IOfferEvaluator, StubOfferEvaluator>();

var app = builder.Build();
app.MapControllers();
app.Run();
