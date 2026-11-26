using GerenciadorDeLivro.Application.Commands.AvaliacaoCommands;
using GerenciadorDeLivro.Application.Commands.LivrosCommands;
using GerenciadorDeLivro.Application.Models.InputModel;
using System.Security.Claims;
using GerenciadorDeLivro.Application.Queries.LivroQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeLivro.API.Controllers;
[Route("api/livros")]
[Authorize]
[ApiController]

public class LivrosController : ControllerBase
{
    private readonly IMediator _mediator;

    public LivrosController(  IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("open-library")]

    public async Task<IActionResult> GetByTituloOpenLibrary( [FromQuery] string titulo, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            return BadRequest("O título do livro é obrigatório.");
        }
        
        var query= new GetBooksOpenLibraryQuery(titulo);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
        
    }
  
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? titulo, CancellationToken cancellationToken)
    {
        if (titulo is not null)
        {
            if (string.IsNullOrWhiteSpace(titulo)) return BadRequest("O título não pode ser vazio.");
            return Ok(await _mediator.Send(new GetLivrosByTituloQuery(titulo.Trim()), cancellationToken));
        }
        
        var query = new GetAllQuery();
        var result = await _mediator.Send(query);
        
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        
        var result = await _mediator.Send(new GetByIdQuery(id));

        if (!result.IsSuccess)
        {
            return NotFound(result.Message);
        }
        
        return Ok(result);
    }

    

    [HttpPost]
    public async Task<IActionResult> Post(InsertLivroCommand command)
    {
     var result= await _mediator.Send(command);
     
     if (!result.IsSuccess)
     {
         return BadRequest(result.Message);
         
     }
     return CreatedAtAction(nameof(GetById), new {id= result.Data}, command);
    }
    
    [HttpPost("{idLivro:guid}/avaliacoes")]
    public async Task<IActionResult> PostAvaliacao([FromRoute] Guid idLivro, [FromBody] InsertAvaliacaoInputModel input, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();
        var command = new InsertAvaliacaoCommand(input.Nota, input.Descricao, userId, idLivro, input.DataInicioLeitura, input.DataFimLeitura);
        var result = await _mediator.Send(command, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(result.Message);
        }
        return CreatedAtAction(nameof(AvaliacoesController.GetById), "Avaliacoes", new { id = result.Data }, result);
    }
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult>  Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteLivroCommand(id));
        if (!result.IsSuccess)
        {
            return NotFound(result.Message);
        }
        return NoContent();
    }
  
}
