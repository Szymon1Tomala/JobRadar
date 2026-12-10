using JobRadar.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<OfferStore>();
builder.Services.AddHttpClient<EvaluatorClient>(http =>
{
    var baseUrl = builder.Configuration["Evaluator:BaseUrl"]
                  ?? throw new InvalidOperationException("Missing configuration: Evaluator:BaseUrl");
    http.BaseAddress = new Uri(baseUrl);
    http.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();
app.MapControllers();
app.Run();
