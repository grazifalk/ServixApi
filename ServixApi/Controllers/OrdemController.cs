using Microsoft.AspNetCore.Mvc;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;

namespace ServixApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdemController : ControllerBase
    {
        private readonly IOrdemService _service;

        public OrdemController(IOrdemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ObterTodosAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _service.ObterPorIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OrdemDto dto)
        {
            var criado = await _service.AdicionarAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = criado.Id }, criado);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] OrdemDto dto)
        {
            if (id != dto.Id) return BadRequest("ID não confere");
            var atualizado = await _service.AtualizarAsync(dto);
            return Ok(atualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sucesso = await _service.RemoverAsync(id);
            return sucesso ? Ok() : NotFound();
        }
    }

}
