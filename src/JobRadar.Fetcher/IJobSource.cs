using System.Text.Json;
using JobRadar.Contracts;

namespace JobRadar.Fetcher;

/// <summary>Where offers come from. Later: EmlFileJobSource, GraphMailJobSource.</summary>
public interface IJobSource
{
    Task<IReadOnlyList<JobOffer>> GetOffersAsync(CancellationToken cancellationToken);
}

/// <summary>Reads offers from a JSON file shipped with the app (samples/offers.json).</summary>
public sealed class SampleJobSource(string path) : IJobSource
{
    public async Task<IReadOnlyList<JobOffer>> GetOffersAsync(CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var offers = await JsonSerializer.DeserializeAsync<List<JobOffer>>(
            stream, JsonSerializerOptions.Web, cancellationToken);
        return offers ?? [];
    }
}
