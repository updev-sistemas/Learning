using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Controllers.v1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class ValuesController : AbstractBase
{
    [HttpGet]
    public virtual IActionResult Get()
    {
        return Ok(new
        {
            Version = "1.0",
            Values = new[] { "Value1", "Value2" }   
        });
    }
}
