using SistemaPedidos.Enums;
namespace SistemaPedidos.Models
{
    public class Pedido
    {
        public int Id {get;set;}
        public string NomeCliente {get;set;}=string.Empty;
        public DateTime DataCriacao {get;set;}= DateTime.UtcNow;
        public StatusPedido Status {get;set;} = StatusPedido.Pendente;
        public decimal Total {get;set;}
        public List<ItemPedido> Items {get;set;} = new();
    }
}