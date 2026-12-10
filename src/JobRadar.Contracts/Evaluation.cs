using System.Text.Json.Serialization;

namespace JobRadar.Contracts;

[JsonConverter(typeof(JsonStringEnumConverter<Verdict>))]
public enum Verdict
{
    Apply,
    Maybe,
    Reject
}

/// <summary>Result of evaluating an offer. Quote is the fragment of the description that justifies the verdict.</summary>
public sealed record Evaluation(Verdict Verdict, string Reason, string? Quote);
