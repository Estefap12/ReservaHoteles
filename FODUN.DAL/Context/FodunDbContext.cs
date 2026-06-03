using FODUN.Entities;
using Microsoft.EntityFrameworkCore;

namespace FODUN.DAL.Context
{
    public class FodunDbContext : DbContext
    {
        public FodunDbContext(DbContextOptions<FodunDbContext> options) : base(options) { }

        public DbSet<Sede> Sedes { get; set; }
        public DbSet<TipoSede> TipoSedes { get; set; }
        public DbSet<Alojamiento> Alojamientos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<DetalleReserva> DetalleReservas { get; set; }
        public DbSet<EstadoReserva> EstadoReservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ← nombre real de la tabla en BD es "TipoSede" sin s
            modelBuilder.Entity<TipoSede>(e =>
            {
                e.ToTable("TipoSede");
                e.HasKey(x => x.TipoSedeId);
            });

            modelBuilder.Entity<Sede>(e =>
            {
                e.ToTable("Sedes");
                e.HasKey(x => x.SedeId);
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
                e.HasOne(x => x.TipoSede)
                 .WithMany(x => x.Sedes)
                 .HasForeignKey(x => x.TipoSedeId);
            });

            modelBuilder.Entity<Alojamiento>(e =>
            {
                e.ToTable("Alojamientos");
                e.HasKey(x => x.AlojamientoId);
                e.HasOne(x => x.Sede)
                 .WithMany(x => x.Alojamientos)
                 .HasForeignKey(x => x.SedeId);
            });

            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");
                e.HasKey(x => x.UsuarioId);
                e.Property(x => x.NroDocumento).IsRequired().HasMaxLength(20);
                e.Property(x => x.DireccionEmail).IsRequired().HasMaxLength(150);
                e.Property(x => x.Clave).IsRequired().HasMaxLength(256);
            });

            modelBuilder.Entity<Reserva>(e =>
            {
                e.ToTable("Reservas");
                e.HasKey(x => x.ReservaId);
                e.Property(x => x.ValorTotal).HasColumnType("decimal(12,2)");
                e.HasOne(x => x.Usuario)
                 .WithMany()
                 .HasForeignKey(x => x.UsuarioId);
                e.HasOne(x => x.Sede)
                 .WithMany()
                 .HasForeignKey(x => x.SedeId);
                e.HasOne(x => x.EstadoReserva)
                 .WithMany()
                 .HasForeignKey(x => x.EstadoReservaId);
            });

            modelBuilder.Entity<DetalleReserva>(e =>
            {
                e.ToTable("DetalleReserva");
                e.HasKey(x => x.DetalleReservaId);
                e.Property(x => x.ValorNoche).HasColumnType("decimal(12,2)");
                e.Property(x => x.SubTotal).HasColumnType("decimal(12,2)");
                e.HasOne(x => x.Reserva)
                 .WithMany(x => x.Detalles)
                 .HasForeignKey(x => x.ReservaId);
                e.HasOne(x => x.Alojamiento)
                 .WithMany()
                 .HasForeignKey(x => x.AlojamientoId);
            });

            modelBuilder.Entity<EstadoReserva>(e =>
            {
                e.ToTable("EstadoReserva");
                e.HasKey(x => x.EstadoReservaId);
            });
        }
    }
}