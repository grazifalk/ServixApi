using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface ILogAlteracaoStatusService
    {
        Task<IEnumerable<LogAlteracaoStatusDto>> ObterTodosAsync();
        Task<IEnumerable<LogAlteracaoStatusDto>> ObterPorOrdemIdAsync(int ordemId);
        Task AdicionarAsync(LogAlteracaoStatusDto dto);
    }

}
