using FinanzasApi.Application.Auth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FinanzasApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginQuery request)
    {
        var userId = await _mediator.Send(request);
        if (userId == null) return Unauthorized(new { error = "Credenciales incorrectas" });
        return Ok(new { success = true, usuarioId = userId });
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegisterCommand request)
    {
        var success = await _mediator.Send(request);
        return Ok(new { success });
    }

    [HttpPost("recuperar")]
    public async Task<IActionResult> Recuperar([FromBody] UpdatePasswordCommand request)
    {
        var success = await _mediator.Send(request);
        return Ok(new { success });
    }
}