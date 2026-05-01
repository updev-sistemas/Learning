using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AuthControllerV2 = Learning.Controllers.v2.AuthController;

namespace Learning.Controllers.v3;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("3.0")]
public class AuthController : AuthControllerV2
{
    [HttpPost("Login", Name = "EndpointAuthLogin")]
    public override async Task<IActionResult> LoginAsync(
        [FromServices] UserManager<IdentityUser> userManager,
        CancellationToken cancellationToken)
    {
        return await base.LoginAsync(userManager, cancellationToken).ConfigureAwait(false);
    }
}