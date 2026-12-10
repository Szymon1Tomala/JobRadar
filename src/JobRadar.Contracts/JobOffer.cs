namespace JobRadar.Contracts;

/// <summary>A job offer as captured from a source (alert e-mail, sample file, ...).</summary>
/// <param name="Source">Portal or source name, e.g. "justjoinit". Together with ExternalId forms the dedup key.</param>
/// <param name="ExternalId">Offer id within the source.</param>
public sealed record JobOffer(
    string Source,
    string ExternalId,
    string Title,
    string Company,
    string Url,
    string? Description,
    DateTimeOffset ReceivedAt);
