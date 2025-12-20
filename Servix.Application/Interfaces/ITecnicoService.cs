using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface ITecnicoService
    {
        Task<IEnumerable<TecnicoDto>> ObterTodosAsync();
        Task<TecnicoDto?> ObterPorIdAsync(int id);
        Task<TecnicoDto> AdicionarAsync(TecnicoDto dto);
        Task<TecnicoDto> AtualizarAsync(TecnicoDto dto);
        Task<bool> RemoverAsync(int id);
    }
}
