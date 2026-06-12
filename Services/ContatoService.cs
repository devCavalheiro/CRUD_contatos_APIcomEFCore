using api_ef_sql.Context;
using api_ef_sql.Models;

namespace api_ef_sql.Services;

public class ContatoService
{
    private readonly AgendaContext _context;

    public ContatoService(AgendaContext context)
    {
        _context = context;
    }

    public List<Contato> ObterTodosContatos()
    {
        return _context.Contatos.ToList();
    }

    public Contato? ObterContatoPorId(int id)
    {
        return _context.Contatos.Find(id);
    }

    public void CriarContato(Contato contato)
    {
        _context.Contatos.Add(contato);
        _context.SaveChanges();
    }

    public bool AtualizarStatusContatoPorId(int id, bool status)
    {
        var contato = ObterContatoPorId(id);

        if (contato == null)
            return false;

        contato.Ativo = status;
        _context.SaveChanges();

        return true;
    }

    public bool AtualizarContatoPorId(int id, Contato contatoAtualizado)
    {
        var contato = ObterContatoPorId(id);

        if (contato == null)
            return false;

        contato.Nome = contatoAtualizado.Nome;
        contato.Telefone = contatoAtualizado.Telefone;
        contato.Ativo = contatoAtualizado.Ativo;

        _context.SaveChanges();

        return true;
    }

    public bool ApagarContatoPorId(int id)
    {
        var contato = ObterContatoPorId(id);

        if (contato == null)
            return false;

        _context.Contatos.Remove(contato);
        _context.SaveChanges();

        return true;
    }
}
