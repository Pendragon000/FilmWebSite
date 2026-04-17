using Microsoft.AspNetCore.Mvc;

namespace FilmWebSite.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
    // GET
    [HttpGet]
    public IActionResult Index()
    {
        return Ok("test");
    }
}