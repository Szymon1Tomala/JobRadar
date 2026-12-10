using Microsoft.AspNetCore.Mvc;

namespace JobRadar.Api.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController(IConfiguration configuration) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(new { status = "ok", service = "api", version = configuration["APP_VERSION"] ?? "dev" });
}
