using Microsoft.AspNetCore.Mvc;
using SignSync.Application.DTOs.Auth;
using SignSync.Application.Interfaces;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequestDto request)
    {
        return Ok(
            await _service.RegisterAsync(request));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequestDto request)
    {
        return Ok(
            await _service.LoginAsync(request));
    }
}