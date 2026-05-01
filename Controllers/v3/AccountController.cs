using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace Learning.Controllers.v3;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("3.0")]
public class AccountController : AbstractBase
{

}
