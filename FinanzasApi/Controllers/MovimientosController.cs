using FinanzasApi.Application.Commands;
using FinanzasApi.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimientosController : ControllerBase
{
    private readonly IMediator _mediator;
    public MovimientosController(IMediator mediator) => _mediator = mediator;

    [HttpGet("{usuarioId}")]
    public async Task<IActionResult> GetAll(int usuarioId) => Ok(await _mediator.Send(new GetMovimientosQuery(usuarioId)));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequest request) => 
        Ok(new { success = await _mediator.Send(new CreateMovimientoCommand(request.UsuarioId, request.Monto, request.Tipo, request.Categoria)) });

    [HttpDelete("{id}/{usuarioId}")]
    public async Task<IActionResult> Delete(int id, int usuarioId) => 
        Ok(new { success = await _mediator.Send(new DeleteMovimientoCommand(id, usuarioId)) });
}
public record CreateRequest(int UsuarioId, decimal Monto, string Tipo, string Categoria);