using Microsoft.AspNetCore.Mvc;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;

namespace ServixApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TecnicoController : ControllerBase
    {
        private readonly ITecnicoService _tecnicoService;

        public TecnicoController(ITecnicoService tecnicoService)
        {
            _tecnicoService = tecnicoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var tecnicos = await _tecnicoService.ObterTodosAsync();
            return Ok(tecnicos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var tecnico = await _tecnicoService.ObterPorIdAsync(id);
            if (tecnico == null)
                return NotFound();

            return Ok(tecnico);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] TecnicoDto dto)
        {
            var novoTecnico = await _tecnicoService.AdicionarAsync(dto);
            return CreatedAtAction(nameof(Get), new { id = novoTecnico.Id }, novoTecnico);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] TecnicoDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID da URL difere do corpo");

            var tecnicoAtualizado = await _tecnicoService.AtualizarAsync(dto);
            return Ok(tecnicoAtualizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var removido = await _tecnicoService.RemoverAsync(id);
            return removido ? NoContent() : NotFound();
        }
    }
}
