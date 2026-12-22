using Identity.DTOs;
using Identity.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Grpc.Core;
namespace Identity.Controllers;

//TODO obrada grpc gresaka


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
    public async Task<IActionResult> Test([FromBody] LoginDTO userDto)
    {
        Console.WriteLine($"Primljen username: {userDto.Username}");

        var res = await  _service.LoginAsync(userDto);
        if (res == null)
        {
            Console.WriteLine("Los username ili password.");
            return Unauthorized("Los username ili password.");
        }
        Console.WriteLine($"Uspesan login za korisnika: {res.Username}");
        return Ok("Uspesan login za korisnika: " + res.Username);
    }
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] RegisterDTO newUser)
    {
        Console.WriteLine($"Primljen je novi korisnik: {newUser.FirstName} {newUser.LastName} koja je smrdljiva pedercina");
        var res = await _service.RegisterAsync(newUser);
        if (res == null)
        {
            Console.WriteLine("Kako si ovo uspeo da sjebes, mentolu.");
            return Unauthorized();
        }
        return Ok("Sve je ok, kurvo.");
    }
}