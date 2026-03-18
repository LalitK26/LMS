using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("LMS Backend is working");
        }
    }
}