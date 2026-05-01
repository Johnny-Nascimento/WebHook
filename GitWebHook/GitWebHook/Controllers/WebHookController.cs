using Microsoft.AspNetCore.Mvc;

namespace GitWebHook.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WebHookController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] object payload)
        {
            return Ok();
        }
    }
}
