using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface IServicoService
    {
        Task<IEnumerable<ServicoDto>> BuscarTodosAsync();
        Task<ServicoDto> BuscarPorIdAsync(int id);
        Task<ServicoDto> CriarAsync(ServicoDto servicoDto);
        Task AtualizarAsync(ServicoDto servicoDto);
        Task RemoverAsync(int id);
    }
}
