using System.Data.Entity;
using RestaurantReservationSystem.Domain.Entities;

namespace RestaurantReservationSystem.Infrastructure.Persistence
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext() : base("name=RestaurantConnection")
      {
   }

        // Nuevo: permitir inyectar cadena de conexión desde ASP.NET Core
 public RestaurantDbContext(string connectionString) : base(connectionString)
 {
 }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
      {
   base.OnModelCreating(modelBuilder);

   // Usuario configuration
            modelBuilder.Entity<Usuario>()
       .HasKey(e => e.Id);

            modelBuilder.Entity<Usuario>()
       .Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

 modelBuilder.Entity<Usuario>()
                .HasIndex(e => e.Email)
     .IsUnique();

  modelBuilder.Entity<Usuario>()
                .Property(e => e.NombreCompleto)
  .IsRequired()
         .HasMaxLength(200);

         modelBuilder.Entity<Usuario>()
    .Property(e => e.PasswordHash)
        .IsRequired()
        .HasMaxLength(500); // align with DB (nvarchar(500)) to avoid pending migration

            modelBuilder.Entity<Usuario>()
           .Property(e => e.Telefono)
   .HasMaxLength(20);

   modelBuilder.Entity<Usuario>()
     .HasRequired(e => e.Rol)
          .WithMany(r => r.Usuarios)
            .HasForeignKey(e => e.RolId)
    .WillCascadeOnDelete(false);

            // Rol configuration
     modelBuilder.Entity<Rol>()
      .ToTable("Roles") // ensure proper table name, avoid default 'Rols'
       .HasKey(e => e.Id);

   modelBuilder.Entity<Rol>()
                .Property(e => e.Nombre)
     .IsRequired()
      .HasMaxLength(100);

     modelBuilder.Entity<Rol>()
 .HasIndex(e => e.Nombre)
     .IsUnique();

   modelBuilder.Entity<Rol>()
        .Property(e => e.Descripcion)
          .HasMaxLength(500);

      // Cliente configuration
     modelBuilder.Entity<Cliente>()
      .HasKey(e => e.Id);

            modelBuilder.Entity<Cliente>()
                .Property(e => e.Nombre)
                .IsRequired()
       .HasMaxLength(200);

            modelBuilder.Entity<Cliente>()
                .Property(e => e.Email)
 .IsRequired()
    .HasMaxLength(255);

       modelBuilder.Entity<Cliente>()
  .HasIndex(e => e.Email)
       .IsUnique();

            modelBuilder.Entity<Cliente>()
                .Property(e => e.Telefono)
       .HasMaxLength(20);

modelBuilder.Entity<Cliente>()
          .Property(e => e.Observaciones)
          .HasMaxLength(1000);

      // Mesa configuration
  modelBuilder.Entity<Mesa>()
  .HasKey(e => e.Id);

  modelBuilder.Entity<Mesa>()
  .Property(e => e.Numero)
          .IsRequired();

         modelBuilder.Entity<Mesa>()
                .HasIndex(e => e.Numero)
    .IsUnique();

       modelBuilder.Entity<Mesa>()
          .Property(e => e.Capacidad)
     .IsRequired();

            modelBuilder.Entity<Mesa>()
          .Property(e => e.Zona)
    .IsRequired()
  .HasMaxLength(50);

     modelBuilder.Entity<Mesa>()
   .Property(e => e.Estado)
      .IsRequired()
            .HasMaxLength(50);

            // Horario configuration
 modelBuilder.Entity<Horario>()
         .HasKey(e => e.Id);

            modelBuilder.Entity<Horario>()
       .Property(e => e.HoraApertura)
             .IsRequired();

  modelBuilder.Entity<Horario>()
       .Property(e => e.HoraCierre)
        .IsRequired();

         modelBuilder.Entity<Horario>()
     .Property(e => e.CapacidadMaxima)
       .IsRequired();

  modelBuilder.Entity<Horario>()
                .Property(e => e.Dia)
       .IsRequired();

            // Reserva configuration
         modelBuilder.Entity<Reserva>()
      .HasKey(e => e.Id);

       modelBuilder.Entity<Reserva>()
                .Property(e => e.FechaReserva)
                .IsRequired();

   modelBuilder.Entity<Reserva>()
          .Property(e => e.HoraReserva)
       .IsRequired();

    modelBuilder.Entity<Reserva>()
     .Property(e => e.NumeroPersonas)
      .IsRequired();

        modelBuilder.Entity<Reserva>()
             .Property(e => e.Estado)
       .IsRequired()
.HasMaxLength(50);

   modelBuilder.Entity<Reserva>()
      .Property(e => e.Observaciones)
            .HasMaxLength(500);

          // Foreign key relationships for Reserva
       modelBuilder.Entity<Reserva>()
                .HasRequired(e => e.Cliente)
       .WithMany(c => c.Reservas)
.HasForeignKey(e => e.ClienteId)
       .WillCascadeOnDelete(true);

   modelBuilder.Entity<Reserva>()
       .HasRequired(e => e.Mesa)
 .WithMany(m => m.Reservas)
    .HasForeignKey(e => e.MesaId)
         .WillCascadeOnDelete(false);

         modelBuilder.Entity<Reserva>()
     .HasRequired(e => e.Usuario)
         .WithMany(u => u.Reservas)
     .HasForeignKey(e => e.UsuarioId)
    .WillCascadeOnDelete(false);
    }
    }
}
