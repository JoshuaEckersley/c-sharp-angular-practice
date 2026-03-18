using Microsoft.AspNetCore.Mvc;

namespace TaskForge.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet("/api/hello")]
    public IActionResult Hello()
    {
        return Ok(new
        {
            Message = "Welcome to TaskForge API!",
            Timestamp = DateTime.UtcNow
        });
    }
}
