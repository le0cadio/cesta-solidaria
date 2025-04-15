using Microsoft.EntityFrameworkCore;
using app.Models;
using app.Models.Ofertas;

namespace app.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<OfertaDoacao> OfertasDoacao { get; set; }
        public DbSet<ItemOferta> ItensOferta { get; set; }
        public DbSet<DataAgendamento> DatasAgendamento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasDiscriminator<string>("TipoDeUsuario")
                .HasValue<UsuarioDoadorPf>("UsuarioDoadorPf")
                .HasValue<UsuarioDoadorPj>("UsuarioDoadorPj")
                .HasValue<UsuarioOng>("UsuarioOng");

            modelBuilder.Entity<UsuarioDoadorPj>()
                .Property(b => b.Cnpj)
                .HasColumnName("Cnpj");
            modelBuilder.Entity<UsuarioOng>()
                .Property(b => b.Cnpj)
                .HasColumnName("Cnpj");

            modelBuilder.Entity<UsuarioDoadorPj>()
                .Property(b => b.RazaoSocial)
                .HasColumnName("RazaoSocial");
            modelBuilder.Entity<UsuarioOng>()
                .Property(b => b.RazaoSocial)
                .HasColumnName("RazaoSocial");

            modelBuilder.Entity<ItemOferta>()
                .HasOne(rd => rd.Oferta)
                .WithMany(r => r.ItensOferta);

            modelBuilder.Entity<DataAgendamento>()
                .HasOne(rd => rd.Oferta)
                .WithMany(r => r.DatasAgendamento);

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<app.Models.UsuarioDoadorPf> UsuarioDoadorPf { get; set; } = default!;
        public DbSet<app.Models.UsuarioDoadorPj> UsuarioDoadorPj { get; set; } = default!;
        public DbSet<app.Models.UsuarioOng> UsuarioOng { get; set; } = default!;
    }
}
