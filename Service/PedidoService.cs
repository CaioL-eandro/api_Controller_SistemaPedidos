using SistemaPedidos.Dtos;
using Microsoft.EntityFrameworkCore;
using SistemaPedidos.Models;
using SistemaPedidos.Enums;
using SistemaPedidos.Interfaces;
using SistemaPedidos.Data;

namespace SistemaPedidos.Service
{
    public class PedidoService : IPedidoService
    {
        private readonly AppDbContext _context;

        public PedidoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Pedido?> BuscarPedido(int id)
        {
            return await _context.Pedidos.FindAsync(id);
            
        }
        public async Task<List<Pedido>> ListarPedidos()
        {
          return await _context.Pedidos.ToListAsync();
             
        }
        public async Task<Pedido> CriarPedido(CreatePedidoDto dto)
        {
            var pedido = new Pedido
            {
                NomeCliente = dto.NomeCliente,
                DataCriacao = DateTime.UtcNow,
                Status = StatusPedido.Pendente,
                Total = 0
            };
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }
        public async Task<bool> AdicionarItemPedido(int id, CreateItemPedidoDto dto)
        {
            var pedido = await _context.Pedidos.Include(p=>p.Items).FirstOrDefaultAsync(p => p.Id == id);
            if (pedido is null)
            {
                return false;
            }

            var itemPedido = new ItemPedido
            {
                NomeProduto = dto.NomeProduto,
                PrecoUnitario = dto.PrecoUnitario,
                Quantidade = dto.Quantidade,
                SubTotal = dto.Quantidade * dto.PrecoUnitario
            };
            pedido.Items.Add(itemPedido);
            pedido.Total += itemPedido.SubTotal;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> AlterarStatus(int id, StatusPedido status)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido is null)
            {
                return false;
            }
            pedido.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}// Alteração no IPedido e Controller