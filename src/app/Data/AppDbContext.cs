using Microsoft.EntityFrameworkCore;
using ProjetoCestaSolidaria.Models;
using app.Models;


namespace ProjetoCestaSolidaria.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<SolicitacaoDoacao> SolicitacaoDoacao { get; set; }
        public DbSet<UsuarioOng> UsuarioOng { get; set; }

        public DbSet<DataAgendamento> DatasAgendamento { get; set; } // ✅ adicionado
    }
}
