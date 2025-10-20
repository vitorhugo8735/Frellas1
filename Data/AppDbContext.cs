using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Frellas1.Models;

namespace Frellas1.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }

        public DbSet<Login> Logins { get; set; }
        public DbSet<Freelancer> Freelancers { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Evento_Freelancer> Evento_Freelancer { get; set; }
        public DbSet<Evento_Funcao> Evento_Funcao { get; set; }
        public DbSet<Freelancer_Disponibilidade> Freelancer_Disponibilidade { get; set; }
        public DbSet<Freelancer_Funcao> Freelancer_Funcao { get; set; }
        public DbSet<Funcao> Funcao { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapear para as tabelas existentes
            modelBuilder.Entity<Login>().ToTable("Login", "dbo");
            modelBuilder.Entity<Freelancer>().ToTable("Freelancer", "dbo");
            modelBuilder.Entity<Empresa>().ToTable("Empresa", "dbo");
            modelBuilder.Entity<Evento>().ToTable("Evento", "dbo");
            modelBuilder.Entity<Evento_Freelancer>().ToTable("Evento_Freelancer", "dbo");
            modelBuilder.Entity<Evento_Funcao>().ToTable("Evento_Funcao", "dbo");
            modelBuilder.Entity<Freelancer_Disponibilidade>().ToTable("Freelancer_Disponibilidade", "dbo");
            modelBuilder.Entity<Freelancer_Funcao>().ToTable("Freelancer_Funcao", "dbo");
            modelBuilder.Entity<Funcao>().ToTable("Funcao", "dbo");


            // Conversor: enum ⇄ string minúscula
            var converter = new ValueConverter<dia_semana, string>(
                v => v.ToString().ToLower(), // enum → string minúscula
                v => (dia_semana)Enum.Parse(typeof(dia_semana), v, true) // string → enum
            );

            modelBuilder.Entity<Freelancer_Disponibilidade>()
                .Property(f => f.dia_semana)
                .HasConversion(converter)
                .HasMaxLength(3);

            modelBuilder.Entity<Evento_Freelancer>()
                .ToTable(tb => tb.UseSqlOutputClause(false));

            base.OnModelCreating(modelBuilder);
        }
    }
}