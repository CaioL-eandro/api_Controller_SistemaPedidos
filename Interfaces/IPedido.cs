using SistemaPedidos.Enums;
using SistemaPedidos.Models;
using SistemaPedidos.Dtos;
namespace SistemaPedidos.Interfaces
{
    public interface IPedidoService
    {
        
        Task< Pedido?> BuscarPedido(int id);
         
        Task<List<Pedido>> ListarPedidos();
        Task <Pedido> CriarPedido( CreatePedidoDto dto);
        Task<bool> AdicionarItemPedido(int id,CreateItemPedidoDto dto);
        Task <bool> AlterarStatus(int id, StatusPedido status);
    }
}