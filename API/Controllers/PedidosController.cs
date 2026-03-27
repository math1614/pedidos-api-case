using API.DTOs;
using AutoMapper;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("pedidos")]
public class PedidosController : ControllerBase
{
    private readonly PedidoService _service;
    private readonly IMapper _mapper;
    private readonly ILogger<PedidosController> _logger;

    public PedidosController(PedidoService service, IMapper mapper, ILogger<PedidosController> logger)
    {
        _service = service;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<PedidoResponseDto>> Criar([FromBody] CreatePedidoDto dto, CancellationToken ct)
    {
        var pedido = _mapper.Map<Domain.Entities.Pedido>(dto);
        pedido.Itens = dto.Itens.Select(_mapper.Map<Domain.Entities.ItemPedido>).ToList();

        var criado = await _service.CriarAsync(pedido, ct);

        _logger.LogInformation(
            "Pedido criado {PedidoId} para {Cliente}. Total={Total}",
            criado.Id, criado.ClienteNome, criado.ValorTotal);

        var response = _mapper.Map<PedidoResponseDto>(criado);
        return CreatedAtAction(nameof(ObterPorId), new { id = response.Id }, response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PedidoResponseDto>> ObterPorId(Guid id, CancellationToken ct)
    {
        var pedido = await _service.ObterAsync(id, ct);
        if (pedido is null) return NotFound();

        return Ok(_mapper.Map<PedidoResponseDto>(pedido));
    }

    [HttpGet]
    public async Task<ActionResult> Listar(
        [FromQuery] Domain.Enums.PedidoStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var paged = await _service.ListarPaginadoAsync(status, pageNumber, pageSize, ct);

        var response = new
        {
            paged.PageNumber,
            paged.PageSize,
            paged.TotalCount,
            paged.TotalPages,
            items = paged.Items.Select(_mapper.Map<PedidoResponseDto>).ToList()
        };

        return Ok(response);
    }

    [HttpPut("{id:guid}/cancelar")]
    public async Task<IActionResult> Cancelar(Guid id, CancellationToken ct)
    {
        try
        {
            await _service.CancelarAsync(id, ct);
            _logger.LogWarning("Pedido cancelado {PedidoId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}/pagar")]
    public async Task<IActionResult> Pagar(Guid id, CancellationToken ct)
    {
        try
        {
            await _service.PagarAsync(id, ct);
            _logger.LogInformation("Pedido pago com sucesso {PedidoId}", id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
