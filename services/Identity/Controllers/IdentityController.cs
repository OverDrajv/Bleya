using System.Linq.Expressions;
using Identity.DTOs;
using Identity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Grpc.Core;
namespace Identity.Controllers;


[ApiController]
[Route("api/[controller]")]
public class IdentityController : ControllerBase
{
    private readonly IIdentityService _service;

    public IdentityController(IIdentityService service)
    {
        _service = service;
    }
    

    [HttpPost("login")]
    public async Task<IActionResult> LoginUser([FromBody] LoginDTO userDto)
    {
        var res = await _service.LoginAsync(userDto);

        return res.Status switch
        {
            LoginStatus.Success => Ok(res.Response),
            LoginStatus.InvalidCredentials => Unauthorized(res.Errors),
            LoginStatus.Unavailable => StatusCode(503, res.Errors),
            LoginStatus.Failed => StatusCode(500, res.Errors),
            _ => StatusCode(500)
        };
    }
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO newUser)
    {
        var res = await _service.RegisterAsync(newUser);

        return res.Status switch
        {
            RegisterStatus.Created => StatusCode(201, res.Response),
            RegisterStatus.Conflict => Conflict(res.Errors),
            RegisterStatus.Invalid => BadRequest(res.Errors),
            RegisterStatus.Unavailable => StatusCode(503, res.Errors),
            RegisterStatus.Failed => StatusCode(500, res.Errors),
            _ => StatusCode(500)
        };
    }
}