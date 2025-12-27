using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public abstract class MyFirstApiBaseController : ControllerBase
{   
    public string Author { get; set; } = "Marcello";

    [HttpGet("heathy")]
    public IActionResult Healthy()
    {
        return Ok("API is healthy");
    }

    protected string GetCustomKey()
    {
        return Request.Headers["MyKey"].ToString();
    }
}
