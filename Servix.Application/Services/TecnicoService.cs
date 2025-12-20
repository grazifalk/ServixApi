using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class TecnicoService : ITecnicoService
    {
        private readonly IMapper _mapper;
        private readonly ServixDbContext _context;

        public TecnicoService(IMapper mapper, ServixDbContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        public async Task<IEnumerable<TecnicoDto>> ObterTodosAsync()
        {
            var tecnicos = await _context.Tecnicos.ToListAsync();
            return _mapper.Map<IEnumerable<TecnicoDto>>(tecnicos);
        }

        public async Task<TecnicoDto?> ObterPorIdAsync(int id)
        {
            var tecnico = await _context.Tecnicos.FindAsync(id);
            return tecnico != null ? _mapper.Map<TecnicoDto>(tecnico) : null;
        }

        public async Task<TecnicoDto> AdicionarAsync(TecnicoDto dto)
        {
            var tecnico = _mapper.Map<Tecnico>(dto);
            _context.Tecnicos.Add(tecnico);
            await _context.SaveChangesAsync();

            return _mapper.Map<TecnicoDto>(tecnico);
        }

        public async Task<TecnicoDto> AtualizarAsync(TecnicoDto dto)
        {
            var tecnico = await _context.Tecnicos.FindAsync(dto.Id);
            if (tecnico == null)
                throw new Exception("Técnico não encontrado");

            _mapper.Map(dto, tecnico); // Atualiza propriedades
            await _context.SaveChangesAsync();

            return _mapper.Map<TecnicoDto>(tecnico);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var tecnico = await _context.Tecnicos.FindAsync(id);
            if (tecnico == null)
                return false;

            _context.Tecnicos.Remove(tecnico);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
