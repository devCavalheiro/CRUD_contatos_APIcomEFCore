using api_ef_sql.Context;
using api_ef_sql.Models;
using Microsoft.AspNetCore.Mvc;

namespace api_ef_sql.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContatoController : ControllerBase
{
    private readonly AgendaContext _context;
    public ContatoController(AgendaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult ObterTodosContatos()
    {
        var contatos = _context.Contatos.ToList();

        return Ok(contatos);
    }

    [HttpGet("{id}")]
    public IActionResult ObterContatoPorId(int id)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound($"Contato com Id {id} não encontrado.");

        return Ok(contato);
    }

    [HttpPost]
    public IActionResult CriarNovoContato(Contato novoContato)
    {
        _context.Contatos.Add(novoContato);

        _context.SaveChanges();

        return CreatedAtAction(
            nameof(ObterContatoPorId),
            new { id = novoContato.Id },
            novoContato
        );
    }

    [HttpPatch("{id}")]
    public IActionResult AtualizarStatusContatoPorId(int id, bool status)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound($"Contato com Id {id} não encontrado.");

        contato.Ativo = status;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult AtualizarContatoPorId(int id, Contato contatoAtualizado)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound($"Contato com Id {id} não encontrado.");

        contato.Nome = contatoAtualizado.Nome;
        contato.Telefone = contatoAtualizado.Telefone;
        contato.Ativo = contatoAtualizado.Ativo;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult ApagarContatoPorId(int id)
    {
        var contato = _context.Contatos.Find(id);

        if (contato == null)
            return NotFound($"Contato com Id {id} não encontrado.");

        _context.Contatos.Remove(contato);

        _context.SaveChanges();

        return NoContent();
    }
}
