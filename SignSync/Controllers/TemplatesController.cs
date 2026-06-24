using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;

namespace SignSync.Controllers
{
    [Authorize(Roles = "Owner")]
    [ApiController]
    [Route("api/[controller]")]
    public class TemplatesController : ControllerBase
    {
        private readonly ITemplateService _service;

        public TemplatesController(ITemplateService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(TemplateDto dto)
        {
            return Ok(await _service.CreateAsync(dto));
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetByCompanyAsync());
        }
    }
}
