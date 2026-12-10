using JobRadar.Contracts;

namespace JobRadar.Api;

/// <summary>Calls the Evaluator service over HTTP. Base address comes from configuration (Evaluator:BaseUrl).</summary>
public sealed class EvaluatorClient(HttpClient http)
{
    public async Task<Evaluation> EvaluateAsync(JobOffer offer, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync("/evaluate", offer, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Evaluation>(cancellationToken)
               ?? throw new InvalidOperationException("Evaluator returned an empty body.");
    }
}
