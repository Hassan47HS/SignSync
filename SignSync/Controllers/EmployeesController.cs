using Microsoft.AspNetCore.Mvc;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;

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
    public async Task<IActionResult> Get(Guid companyId)
    {
        var result = await _service.GetAllAsync(companyId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return Ok(result);
    }
}