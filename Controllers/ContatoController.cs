using api_ef_sql.Models;
using api_ef_sql.Services;
using Microsoft.AspNetCore.Mvc;

namespace api_ef_sql.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContatoController : ControllerBase
{
    private readonly ContatoService _service;
    public ContatoController(ContatoService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ObterTodosContatos()
    {
        var contatos = _service.ObterTodosContatos();

        return Ok(contatos);
    }

    [HttpGet("{id}")]
    public IActionResult ObterContatoPorId(int id)
    {
        var contato = _service.ObterContatoPorId(id);

        if (contato == null)
            return NotFound($"Contato de ID {id} não encontrado.");

        return Ok(contato);
    }

    [HttpPost]
    public IActionResult CriarNovoContato(Contato novoContato)
    {
        _service.CriarContato(novoContato);

        return CreatedAtAction(
            nameof(ObterContatoPorId),
            new { id = novoContato.Id },
            novoContato
        );
    }

    [HttpPatch("{id}")]
    public IActionResult AtualizarStatusContatoPorId(int id, bool status)
    {
        var sucesso = _service.AtualizarStatusContatoPorId(id, status);

        if (!sucesso)
            return NotFound($"Contato de ID {id} não encontrado.");

        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult AtualizarContatoPorId(int id, Contato contatoAtualizado)
    {
        var sucesso = _service.AtualizarContatoPorId(id, contatoAtualizado);

        if (!sucesso)
            return NotFound($"Contato de ID {id} não encontrado.");

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult ApagarContatoPorId(int id)
    {
        var sucesso = _service.ApagarContatoPorId(id);

        if (!sucesso)
            return NotFound($"Contato de ID {id} não encontrado.");

        return NoContent();
    }
}
