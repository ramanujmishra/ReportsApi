using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ReportsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy= "ApiRead")]
    public class SecureIfOnlyUserToAPICommunicationController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Secure data for authenticated user");
        }
    }
}
