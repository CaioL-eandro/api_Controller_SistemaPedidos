using SistemaPedidos.Enums;
namespace SistemaPedidos.Dtos
{
    public class AlterarStatusDto
    {
        public StatusPedido Status {get;set;}
        public AlterarStatusDto(StatusPedido status)
        {
            if(!Enum.IsDefined(typeof(StatusPedido),status))
            {
                throw new ArgumentException("Status Inválido");
            }
            Status = status;
        }
    }
    
}