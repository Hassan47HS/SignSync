using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SignSync.Application.Interfaces;

namespace SignSync.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SignatureController : ControllerBase
    {
        private readonly ISignatureService _service;

        public SignatureController(ISignatureService service)
        {
            _service = service;
        }

        [HttpGet("generate")]
        public async Task<IActionResult> Generate(
            Guid employeeId,
            Guid templateId)
        {
            var result = await _service.GenerateAsync(
                employeeId,
                templateId);

            return Ok(result);
        }
    }
}