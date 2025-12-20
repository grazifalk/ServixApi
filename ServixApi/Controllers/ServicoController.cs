using Microsoft.AspNetCore.Mvc;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;

namespace ServixApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicoController : ControllerBase
    {
        private readonly IServicoService _servicoService;

        public ServicoController(IServicoService servicoService)
        {
            _servicoService = servicoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get() =>
            Ok(await _servicoService.BuscarTodosAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var servico = await _servicoService.BuscarPorIdAsync(id);
            if (servico == null) return NotFound();
            return Ok(servico);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ServicoDto dto)
        {
            var criado = await _servicoService.CriarAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] ServicoDto dto)
        {
            if (id != dto.Id) return BadRequest();
            await _servicoService.AtualizarAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _servicoService.RemoverAsync(id);
            return NoContent();
        }
    }
}
