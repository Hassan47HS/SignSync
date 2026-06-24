using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;

[Authorize(Roles = "Owner")]
[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _service;

    public EmployeesController(IEmployeeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }
}