using Microsoft.EntityFrameworkCore;
using Servix.Application.DTOs;
using Servix.Application.Interfaces;
using ServixApi.Data;
using ServixApi.Domain.Entites;

namespace Servix.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly ServixDbContext _context;

        public ClienteService(ServixDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ClienteDto>> ObterTodosAsync()
        {
            return await _context.Clientes
                .Select(c => new ClienteDto
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Email = c.Email,
                    Telefone = c.Telefone
                })
                .ToListAsync();
        }

        public async Task<ClienteDto> ObterPorIdAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return null;

            return new ClienteDto
            {
                Id = cliente.Id,
                Nome = cliente.Nome,
                Email = cliente.Email,
                Telefone = cliente.Telefone
            };
        }

        public async Task AdicionarAsync(ClienteDto dto)
        {
            var cliente = new Cliente
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Telefone = dto.Telefone
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(ClienteDto dto)
        {
            var cliente = await _context.Clientes.FindAsync(dto.Id);
            if (cliente == null) return;

            cliente.Nome = dto.Nome;
            cliente.Email = dto.Email;
            cliente.Telefone = dto.Telefone;

            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return;

            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }

}
