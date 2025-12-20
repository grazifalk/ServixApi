using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface IOrdemService
    {
        Task<IEnumerable<OrdemDto>> ObterTodosAsync();
        Task<OrdemDto?> ObterPorIdAsync(int id);
        Task<OrdemDto> AdicionarAsync(OrdemDto dto);
        Task<OrdemDto> AtualizarAsync(OrdemDto dto);
        Task<bool> RemoverAsync(int id);
    }

}
