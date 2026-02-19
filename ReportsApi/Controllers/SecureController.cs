using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ReportsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles ="api.read.app")]
    public class SecureController : ControllerBase
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Secure data from Azure AD protected API");
        }
    }
}
