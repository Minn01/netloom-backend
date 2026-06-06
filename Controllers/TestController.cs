using Microsoft.AspNetCore.Mvc;

namespace netloom_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHello()
    {
        return Ok("Hello World from .NET API!");
    }
}
