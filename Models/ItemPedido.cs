namespace SistemaPedidos.Models
{
    public class ItemPedido
    {
        public int Id {get;set;}
        public string NomeProduto {get;set;}=string.Empty;
        public decimal PrecoUnitario {get;set;}
        public int Quantidade {get;set;}
        public decimal SubTotal{get;set;}
    }
}
