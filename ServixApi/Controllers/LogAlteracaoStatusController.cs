using Microsoft.AspNetCore.Mvc;
using Servix.Application.Interfaces;

namespace ServixApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogAlteracaoStatusController : ControllerBase
    {
        private readonly ILogAlteracaoStatusService _service;

        public LogAlteracaoStatusController(ILogAlteracaoStatusService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _service.ObterTodosAsync());

        [HttpGet("ordem/{ordemId}")]
        public async Task<IActionResult> GetByOrdemId(int ordemId) =>
            Ok(await _service.ObterPorOrdemIdAsync(ordemId));
    }

}
