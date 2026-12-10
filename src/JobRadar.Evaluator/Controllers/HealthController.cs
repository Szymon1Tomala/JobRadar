using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Evaluator.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { status = "ok", service = "evaluator", version = configuration["APP_VERSION"] ?? "dev" });
}
