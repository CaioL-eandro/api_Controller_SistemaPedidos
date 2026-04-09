namespace SistemaPedidos.Dtos
{
    public class CreateItemPedidoDto
    {
        public string NomeProduto{get;set;} =string.Empty;
        public decimal PrecoUnitario {get;set;}
        public int Quantidade {get;set;}
    }
}