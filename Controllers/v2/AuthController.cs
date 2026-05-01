using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AuthControllerV1 = Learning.Controllers.v1.AuthController;

namespace Learning.Controllers.v2;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("2.0")]
public class AuthController : AuthControllerV1
{
    [HttpPost("Login", Name = "EndpointAuthLogin")]
    public override async Task<IActionResult> LoginAsync(
    [FromServices] UserManager<IdentityUser> userManager,
    CancellationToken cancellationToken)
    {
        return await base.LoginAsync(userManager, cancellationToken).ConfigureAwait(false);
    }
}