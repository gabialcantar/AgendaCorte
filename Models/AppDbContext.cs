using Microsoft.EntityFrameworkCore;

namespace AgendaCorte.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Cadastro> Cadastros { get; set; }

    }
}
