using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Controllers.v1;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
public class AuthController : AbstractBase
{
    [HttpPost("Login", Name = "EndpointAuthLogin")]
    public virtual async Task<IActionResult> LoginAsync(
        [FromServices] UserManager<IdentityUser> userManager,
        CancellationToken cancellationToken)
    {
        await Task.CompletedTask.ConfigureAwait(false);

        return Ok(new
        {
            Version = "1.0",
            Message = "Login successful"
        });
    }
}