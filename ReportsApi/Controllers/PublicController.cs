using Microsoft.AspNetCore.Mvc;

namespace ReportsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Public endpoint - no auth required");
        }
    }
   
}
