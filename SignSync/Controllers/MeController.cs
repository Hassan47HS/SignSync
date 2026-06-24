using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;

[Authorize]
[ApiController]
[Route("api/me")]
public class MeController : ControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public MeController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new CurrentUserDto
        {
            Email = _currentUser.Email,
            Role = _currentUser.Role,
            CompanyId = _currentUser.CompanyId
        });
    }
}