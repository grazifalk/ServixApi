using Servix.Application.DTOs;

namespace Servix.Application.Interfaces
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoDto>> ObterTodosAsync();
        Task<ProdutoDto> ObterPorIdAsync(int id);
        Task AdicionarAsync(ProdutoDto produtoDto);
        Task AtualizarAsync(ProdutoDto produtoDto);
        Task RemoverAsync(int id);
    }
}
