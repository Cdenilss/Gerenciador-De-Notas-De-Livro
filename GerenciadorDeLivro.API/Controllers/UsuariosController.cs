using System.ComponentModel.DataAnnotations;
using GerenciadorDeLivro.Application.Commands.UsuarioCommands;
using GerenciadorDeLivro.Application.Models.InputModel;
using GerenciadorDeLivro.Application.Queries.UsuarioQueries;
using MediatR;
using System.Security.Claims;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace GerenciadorDeLivro.API.Controllers;

[ApiController]
[Authorize]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    
    private readonly IMediator _mediator;
    
    public UsuariosController( IMediator mediator)
    {
        
        _mediator = mediator;
    }

    [HttpGet("me/relatorios/leituras/{ano:int}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GetRelatorioLeituras([FromRoute] int ano, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Unauthorized();

        var result = await _mediator.Send(new GetRelatorioLeiturasQuery(userId, ano), cancellationToken);
        if (!result.IsSuccess)
            return BadRequest(result.Message);

        return File(result.Data!, "application/pdf", $"relatorio-leituras-{ano}.pdf");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task <IActionResult> GetAll([FromQuery, Range(1, 214748365)] int pagina = 1, CancellationToken cancellationToken = default)
    {
        var result =  await _mediator.Send(new GetAllUserQuery(pagina), cancellationToken);
        
       return Ok(result);
    }
    [Authorize(Roles = "Admin")]
    [HttpGet("{id:guid}")]
    public async Task <IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetByIdUserQuery(id));

        if (!result.IsSuccess)
        {
            return NotFound(result.Message);
        }
       return Ok(result);
    }
    
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Post(InsertUsuarioCommand command)
    {
      var result = await _mediator.Send(command);

      if (!result.IsSuccess)
      {
          return BadRequest(result.Message);
      }

      return CreatedAtAction(nameof(GetById),new { id = result.Data }, result);
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Put(
        Guid id, [FromBody] UpdateUsuarioInputModel input)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        if (userId != id) return Forbid();
        var command = new PutUsuarioCommand(id, input.Nome, input.Email);
        GerenciadorDeLivro.Application.Models.Results.ResultViewModel result;
        try
        {
            result = await _mediator.Send(command);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql && sql.Message.Contains("IX_Usuarios_Email"))
        {
            return Conflict("Esse e-mail já está cadastrado.");
        }

        if (result.IsSuccess) return NoContent();
        return result.Message == "Usuario não encontrado" ? NotFound(result.Message) : Conflict(result.Message);
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteUsuarioCommand(id));
        if (!result.IsSuccess)
            return NotFound(result.Message);
        
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("recuperacao-senha/solicitacoes")]
    [EnableRateLimiting("password-recovery-request")]

    public async Task<IActionResult> RequestRecoveryPassword(PasswordRecoveryCommand command)
    { 
        await _mediator.Send( command);
        return Ok(new { message = "Se houver uma conta com esse e-mail, enviaremos as instruções de recuperação." });
    }

    [AllowAnonymous]
    [HttpPost("recuperacao-senha/alteracoes")]
    [EnableRateLimiting("password-recovery-change")]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command)
    {
       var result= await _mediator.Send(command);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        return NoContent();
    }
    
    
}
