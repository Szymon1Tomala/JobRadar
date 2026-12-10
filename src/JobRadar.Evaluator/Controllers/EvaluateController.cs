using JobRadar.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Evaluator.Controllers;

[ApiController]
[Route("evaluate")]
public sealed class EvaluateController(IOfferEvaluator evaluator) : ControllerBase
{
    [HttpPost]
    public Task<Evaluation> Evaluate(JobOffer offer, CancellationToken cancellationToken) =>
        evaluator.EvaluateAsync(offer, cancellationToken);
}
