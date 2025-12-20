using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly ServixDbContext _context;

        public ProdutoService(ServixDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProdutoDto>> ObterTodosAsync()
        {
            return await _context.Produtos
                .Select(p => new ProdutoDto
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Descricao = p.Descricao
                })
                .ToListAsync();
        }

        public async Task<ProdutoDto> ObterPorIdAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return null;

            return new ProdutoDto
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao
            };
        }

        public async Task AdicionarAsync(ProdutoDto dto)
        {
            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao
            };

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ProdutoDto dto)
        {
            var produto = await _context.Produtos.FindAsync(dto.Id);
            if (produto == null) return;

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null) return;

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }
    }
}
