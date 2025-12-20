using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class OrdemService : IOrdemService
    {
        private readonly ServixDbContext _context;
        private readonly IMapper _mapper;

        public OrdemService(ServixDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrdemDto>> ObterTodosAsync()
        {
            var ordens = await _context.Ordens.ToListAsync();
            return _mapper.Map<IEnumerable<OrdemDto>>(ordens);
        }

        public async Task<OrdemDto?> ObterPorIdAsync(int id)
        {
            var ordem = await _context.Ordens.FindAsync(id);
            return _mapper.Map<OrdemDto>(ordem);
        }

        public async Task<OrdemDto> AdicionarAsync(OrdemDto dto)
        {
            var entidade = _mapper.Map<Ordem>(dto);
            _context.Ordens.Add(entidade);
            await _context.SaveChangesAsync();
            return _mapper.Map<OrdemDto>(entidade);
        }

        public async Task<OrdemDto> AtualizarAsync(OrdemDto dto)
        {
            var entidade = await _context.Ordens.FindAsync(dto.Id);
            if (entidade == null)
                throw new Exception("Ordem não encontrada");

            string statusAntigo = entidade.Status ?? "";

            // Mapeia alterações
            _mapper.Map(dto, entidade);
            await _context.SaveChangesAsync();

            if (statusAntigo != dto.Status)
            {
                var log = new LogAlteracaoStatus
                {
                    OrdemId = entidade.Id,
                    StatusAntigo = statusAntigo,
                    StatusNovo = dto.Status,
                    DataAlteracao = DateTime.Now
                };

                _context.LogAlteracaoStatus.Add(log);
                await _context.SaveChangesAsync();
            }

            return _mapper.Map<OrdemDto>(entidade);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            var entidade = await _context.Ordens.FindAsync(id);
            if (entidade == null) return false;

            _context.Ordens.Remove(entidade);
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
