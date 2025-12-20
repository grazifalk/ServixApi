using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class LogAlteracaoStatusService : ILogAlteracaoStatusService
    {
        private readonly ServixDbContext _context;
        private readonly IMapper _mapper;

        public LogAlteracaoStatusService(ServixDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LogAlteracaoStatusDto>> ObterTodosAsync()
        {
            var logs = await _context.LogAlteracaoStatus.ToListAsync();
            return _mapper.Map<IEnumerable<LogAlteracaoStatusDto>>(logs);
        }

        public async Task<IEnumerable<LogAlteracaoStatusDto>> ObterPorOrdemIdAsync(int ordemId)
        {
            var logs = await _context.LogAlteracaoStatus
                .Where(l => l.OrdemId == ordemId)
                .OrderByDescending(l => l.DataAlteracao)
                .ToListAsync();

            return _mapper.Map<IEnumerable<LogAlteracaoStatusDto>>(logs);
        }

        public async Task AdicionarAsync(LogAlteracaoStatusDto dto)
        {
            var entidade = _mapper.Map<LogAlteracaoStatus>(dto);
            entidade.DataAlteracao = DateTime.Now; // segurança caso o DTO não tenha
            _context.LogAlteracaoStatus.Add(entidade);
            await _context.SaveChangesAsync();
        }
    }

}
