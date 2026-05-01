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

        [HttpGet]
        public IActionResult Get()
        {
            return Content(@"
            <html>
              <body style='text-align:center; font-family:sans-serif;'>
                <h1>API Online</h1>
                <img src='https://http.cat/images/200.jpg' width='400'/>
                <p>Status: OK</p>
              </body>
            </html>
            ", "text/html");
        }
    }
}
