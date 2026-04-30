using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Controllers.v2;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("2.0")]
public class ValuesController : AbstractBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Version = "2.0",
            Values = new[] { "Value1", "Value2" }
        });
    }
}
