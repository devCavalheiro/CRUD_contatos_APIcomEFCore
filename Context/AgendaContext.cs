using api_ef_sql.Models;
using Microsoft.EntityFrameworkCore;

namespace api_ef_sql.Context;

public class AgendaContext : DbContext
{
    public AgendaContext(DbContextOptions<AgendaContext> options)
        : base(options) { }

    public DbSet<Contato> Contatos { get; set; }
}
