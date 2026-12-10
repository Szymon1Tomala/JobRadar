using JobRadar.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Api.Controllers;

[ApiController]
[Route("offers")]
public sealed class OffersController(
    OfferStore store,
    EvaluatorClient evaluator,
    ILogger<OffersController> logger) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<StoredOffer> GetAll() => store.All();

    [HttpGet("{source}/{externalId}")]
    public ActionResult<StoredOffer> Get(string source, string externalId) =>
        store.TryGet(source, externalId, out var stored) ? stored! : NotFound();

    [HttpPost]
    public async Task<ActionResult<StoredOffer>> Create(JobOffer offer, CancellationToken cancellationToken)
    {
        if (store.TryGet(offer.Source, offer.ExternalId, out var existing))
            return Ok(existing);

        Evaluation? evaluation = null;
        try
        {
            evaluation = await evaluator.EvaluateAsync(offer, cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Keep the offer even if the evaluator is down; it can be re-evaluated later.
            logger.LogWarning(ex, "Evaluation failed for {Source}/{ExternalId}", offer.Source, offer.ExternalId);
        }

        var stored = new StoredOffer(offer, evaluation);
        store.Save(stored);
        return CreatedAtAction(nameof(Get), new { source = offer.Source, externalId = offer.ExternalId }, stored);
    }
}
