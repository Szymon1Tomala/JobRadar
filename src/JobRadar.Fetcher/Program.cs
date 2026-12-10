using System.Net.Http.Json;
using JobRadar.Fetcher;

// Run-once: read offers from the source, post them to the API, exit.
// Exit code != 0 marks the Container Apps Job execution as failed.
var apiBaseUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:5050";
var samplesPath = Path.Combine(AppContext.BaseDirectory, "samples", "offers.json");

IJobSource source = new SampleJobSource(samplesPath);
using var http = new HttpClient { BaseAddress = new Uri(apiBaseUrl), Timeout = TimeSpan.FromSeconds(60) };

var offers = await source.GetOffersAsync(CancellationToken.None);
Console.WriteLine($"Fetched {offers.Count} offers, posting to {apiBaseUrl}");

var failed = 0;
foreach (var offer in offers)
{
    try
    {
        using var response = await http.PostAsJsonAsync("/offers", offer);
        Console.WriteLine($"{(int)response.StatusCode} {offer.Source}/{offer.ExternalId} {offer.Title}");
        if (!response.IsSuccessStatusCode) failed++;
    }
    catch (HttpRequestException ex)
    {
        Console.Error.WriteLine($"ERR {offer.Source}/{offer.ExternalId}: {ex.Message}");
        failed++;
    }
}

Console.WriteLine($"Done: {offers.Count - failed} ok, {failed} failed");
return failed == 0 ? 0 : 1;
