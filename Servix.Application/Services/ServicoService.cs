using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class ServicoService : IServicoService
    {
        private readonly ServixDbContext _context;
        private readonly IMapper _mapper;

        public ServicoService(ServixDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ServicoDto>> BuscarTodosAsync()
        {
            var servicos = await _context.Servicos.ToListAsync();
            return _mapper.Map<IEnumerable<ServicoDto>>(servicos);
        }

        public async Task<ServicoDto> BuscarPorIdAsync(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            return _mapper.Map<ServicoDto>(servico);
        }

        public async Task<ServicoDto> CriarAsync(ServicoDto servicoDto)
        {
            var servico = _mapper.Map<Servico>(servicoDto);
            _context.Servicos.Add(servico);
            await _context.SaveChangesAsync();
            return _mapper.Map<ServicoDto>(servico);
        }

        public async Task AtualizarAsync(ServicoDto servicoDto)
        {
            var servico = await _context.Servicos.FindAsync(servicoDto.Id);
            if (servico == null) return;

            _mapper.Map(servicoDto, servico);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var servico = await _context.Servicos.FindAsync(id);
            if (servico == null) return;

            _context.Servicos.Remove(servico);
            await _context.SaveChangesAsync();
        }
    }
}
