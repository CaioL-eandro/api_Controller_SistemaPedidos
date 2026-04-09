using Microsoft.AspNetCore.Mvc;
using SistemaPedidos.Dtos;
using SistemaPedidos.Interfaces;

namespace SistemaPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _service;
        public PedidoController(IPedidoService service)
        {
            _service = service;
        }
        [HttpGet("Pedidos")]
        public async Task<ActionResult> ListarPedidos()
        {
            var pedidos = await _service.ListarPedidos();
            return Ok(pedidos);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> BuscarPedido(int id)
        {
            var pedido = await _service.BuscarPedido(id);
            if (pedido is null)
            {
                return NotFound(new { mensagem = "Pedido não encontrado" });
            }
            return Ok(pedido);
        }
        [HttpPost]

        public async Task<ActionResult> CriarPedido([FromBody] CreatePedidoDto dto)
        {
            var pedido = await _service.CriarPedido(dto);
            return CreatedAtAction(nameof(BuscarPedido), new { id = pedido.Id }, pedido);
        }
        [HttpPost("{id}/itens")]
        public async Task<ActionResult> AdicionarItemPedido(int id, CreateItemPedidoDto dto)
        {
            var sucesso = await _service.AdicionarItemPedido(id, dto);
            if (!sucesso)
            {
                return NotFound(new { mensagem = "Pedido não encontrado" });
            }
            return Ok(new { mensagem = "Item adicionado com sucesso." });
        }
        [HttpPut("{id}/status")]
        public async Task<ActionResult> AlterarStatus(int id, [FromBody] AlterarStatusDto dto)
        {
            var sucesso = await _service.AlterarStatus(id, dto.Status);
            if (!sucesso)
            {
                return NotFound(new { mensagem = "Pedido não encontrado." });
            }
            return NoContent();
        }
    }
}
