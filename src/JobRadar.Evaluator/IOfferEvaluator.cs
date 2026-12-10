using JobRadar.Contracts;

namespace JobRadar.Evaluator;

public interface IOfferEvaluator
{
    Task<Evaluation> EvaluateAsync(JobOffer offer, CancellationToken cancellationToken);
}

/// <summary>Stage 1 placeholder: no LLM, always returns the same verdict.</summary>
public sealed class StubOfferEvaluator : IOfferEvaluator
{
    public Task<Evaluation> EvaluateAsync(JobOffer offer, CancellationToken cancellationToken) =>
        Task.FromResult(new Evaluation(Verdict.Maybe, "Stub evaluator: no LLM yet.", Quote: null));
}
