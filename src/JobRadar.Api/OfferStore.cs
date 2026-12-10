using System.Collections.Concurrent;
using JobRadar.Contracts;

namespace JobRadar.Api;

public sealed record StoredOffer(JobOffer Offer, Evaluation? Evaluation);

/// <summary>In-memory store, lost on restart. Replaced by a database in a later stage.</summary>
public sealed class OfferStore
{
    private readonly ConcurrentDictionary<(string Source, string ExternalId), StoredOffer> _offers = new();

    public bool TryGet(string source, string externalId, out StoredOffer? stored) =>
        _offers.TryGetValue((source, externalId), out stored);

    public void Save(StoredOffer stored) =>
        _offers[(stored.Offer.Source, stored.Offer.ExternalId)] = stored;

    public IReadOnlyList<StoredOffer> All() =>
        _offers.Values.OrderByDescending(o => o.Offer.ReceivedAt).ToList();
}
