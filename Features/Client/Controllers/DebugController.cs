[ApiController]
[Route("api/eventhandler/debug")]
public class DebugController : ControllerBase
{
    [HttpGet("headers")]
    public IActionResult GetHeaders()
    {
        return Ok(new
        {
            allHeaders = Request.Headers.ToDictionary(x => x.Key, x => x.Value.ToString()),
            xUserId = Request.Headers["X-User-Id"].ToString(),
            authorization = Request.Headers["Authorization"].ToString(),
            hasXUserId = Request.Headers.ContainsKey("X-User-Id")
        });
    }
}