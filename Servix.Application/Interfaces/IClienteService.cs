using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface IClienteService
    {
        Task<IEnumerable<ClienteDto>> ObterTodosAsync();
        Task<ClienteDto> ObterPorIdAsync(int id);
        Task AdicionarAsync(ClienteDto cliente);
        Task AtualizarAsync(ClienteDto cliente);
        Task RemoverAsync(int id);
    }

}
