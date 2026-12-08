using Microsoft.AspNetCore.Mvc;

namespace OpsIntel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet(Name = "GetHealth")]
    public IActionResult Get()
    {
        return Ok(new
        {
            service = "OpsIntel",
            status = "Healthy"
        });
    }
}