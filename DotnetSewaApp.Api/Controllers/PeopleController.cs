using DotnetSewaApp.Api.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetSewaApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PeopleController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous] //unprotected api resource
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost]
    // [Authorize] //protected api resource
    [Authorize(Roles = Roles.Admin)] //only admin can access this api resource
    public IActionResult Post()
    {
        return Ok();
    }
}