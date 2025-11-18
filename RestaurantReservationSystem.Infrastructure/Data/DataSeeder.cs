using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using RestaurantReservationSystem.Domain.Entities;
using RestaurantReservationSystem.Infrastructure.Persistence;

namespace RestaurantReservationSystem.Infrastructure.Data
{
    public static class DataSeeder
    {
   /// <summary>
        /// Pobla la base de datos con datos iniciales
   /// </summary>
        public static async Task SeedDataAsync(RestaurantDbContext context)
        {
    try
      {
                Console.WriteLine("Iniciando seeding de datos (idempotente)...");

                // 1. Seed Roles
         if (!context.Roles.Any())
  {
         await SeedRolesAsync(context);
     }

     // 2. Seed Usuarios (después de roles para obtener IDs)
          if (!context.Usuarios.Any())
  {
          await SeedUsuariosAsync(context);
                }

                // 3. Seed Horarios
          if (!context.Horarios.Any())
  {
          await SeedHorariosAsync(context);
   }

   // 4. Seed Mesas
       if (!context.Mesas.Any())
  {
       await SeedMesasAsync(context);
      }

      // 5. Seed Clientes
        if (!context.Clientes.Any())
  {
        await SeedClientesAsync(context);
     }

     Console.WriteLine("Seeding completado (idempotente).");
         }
    catch (Exception ex)
      {
                Console.WriteLine($"Error durante el seeding: {ex.Message}");
     Console.WriteLine($"Stack trace: {ex.StackTrace}");
              throw;
        }
 }

        private static async Task SeedRolesAsync(RestaurantDbContext context)
        {
            try
            {
 var roles = new List<Rol>
             {
          new Rol
       {
   Nombre = "Administrador",
              Descripcion = "Gestiona el sistema completo",
      CreatedAt = DateTime.Now,
 UpdatedAt = DateTime.Now,
         IsActive = true
           },
        new Rol
           {
     Nombre = "Mesero",
Descripcion = "Toma pedidos y reservas",
        CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
                 IsActive = true
       },
            new Rol
 {
            Nombre = "Cocinero",
   Descripcion = "Prepara alimentos",
      CreatedAt = DateTime.Now,
           UpdatedAt = DateTime.Now,
       IsActive = true
               },
         new Rol
 {
     Nombre = "Cliente",
          Descripcion = "Usuario que hace reservas",
 CreatedAt = DateTime.Now,
           UpdatedAt = DateTime.Now,
        IsActive = true
              }
        };

         context.Roles.AddRange(roles);
  await context.SaveChangesAsync();

    Console.WriteLine($"? {roles.Count} roles creados correctamente.");
          }
    catch (Exception ex)
         {
     throw new Exception("Error al crear roles", ex);
     }
   }

     private static async Task SeedUsuariosAsync(RestaurantDbContext context)
        {
            try
    {
  // Asegurar que existan roles requeridos
      var rolAdmin = context.Roles.FirstOrDefault(r => r.Nombre == "Administrador")
 ?? context.Roles.First();
           var rolMesero = context.Roles.FirstOrDefault(r => r.Nombre == "Mesero")
 ?? context.Roles.First();

    var usuarios = new List<Usuario>
     {
new Usuario
       {
    NombreUsuario = "admin",
     NombreCompleto = "Admin Principal",
    Email = "admin@restaurant.com",
   PasswordHash = HashPassword("Admin123!"),
     Telefono = "+51999000001",
     RolId = rolAdmin.Id,
    CreatedAt = DateTime.Now,
          UpdatedAt = DateTime.Now,
      IsActive = true
  },
       new Usuario
      {
           NombreUsuario = "juan.mesero",
             NombreCompleto = "Juan Mesero",
           Email = "juan@restaurant.com",
              PasswordHash = HashPassword("Juan123!"),
        Telefono = "+51999000002",
            RolId = rolMesero.Id,
     CreatedAt = DateTime.Now,
          UpdatedAt = DateTime.Now,
             IsActive = true
        }
    };

                context.Usuarios.AddRange(usuarios);
        await context.SaveChangesAsync();

      Console.WriteLine($"? {usuarios.Count} usuarios creados correctamente.");
 Console.WriteLine("  Credenciales por defecto:");
      Console.WriteLine("  - admin@restaurant.com / Admin123!");
  Console.WriteLine("  - juan@restaurant.com / Juan123!");
           Console.WriteLine("  - maria@restaurant.com / Maria123!");
            }
            catch (Exception ex)
  {
       throw new Exception("Error al crear usuarios", ex);
   }
        }

        private static async Task SeedHorariosAsync(RestaurantDbContext context)
        {
            try
            {
                var horarios = new List<Horario>
        {
            // Lunes
            new Horario
            {
                Dia = DayOfWeek.Monday,  // = 1
                HoraApertura = new TimeSpan(8, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Martes
            new Horario
            {
                Dia = DayOfWeek.Tuesday,  // = 2
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Miércoles
            new Horario
            {
                Dia = DayOfWeek.Wednesday,  // = 3
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Jueves
            new Horario
            {
                Dia = DayOfWeek.Thursday,  // = 4
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Viernes
            new Horario
            {
                Dia = DayOfWeek.Friday,  // = 5
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Sábado
            new Horario
            {
                Dia = DayOfWeek.Saturday,  // = 6
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            },
            // Domingo
            new Horario
            {
                Dia = DayOfWeek.Sunday,  // = 0
                HoraApertura = new TimeSpan(12, 0, 0),
                HoraCierre = new TimeSpan(23, 0, 0),
                CapacidadMaxima = 50,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                IsActive = true
            }
        };

                context.Horarios.AddRange(horarios);
                await context.SaveChangesAsync();

                Console.WriteLine($"✓ {horarios.Count} horarios creados correctamente (Lun-Dom 12:00-23:00).");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear horarios", ex);
            }
        }

        private static async Task SeedMesasAsync(RestaurantDbContext context)
        {
      try
      {
   var mesas = new List<Mesa>
      {
       // Mesas 1-4: Interior, Capacidad 2
         new Mesa
   {
      Numero = 1,
 Zona = "Interior",
          Capacidad = 2,
     Estado = "Disponible",
   CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
            IsActive = true
         },
        new Mesa
       {
        Numero = 2,
   Zona = "Interior",
   Capacidad = 2,
      Estado = "Disponible",
             CreatedAt = DateTime.Now,
        UpdatedAt = DateTime.Now,
      IsActive = true
},
           new Mesa
      {
         Numero = 3,
              Zona = "Interior",
      Capacidad = 2,
            Estado = "Disponible",
            CreatedAt = DateTime.Now,
       UpdatedAt = DateTime.Now,
               IsActive = true
         },
            new Mesa
               {
        Numero = 4,
           Zona = "Interior",
            Capacidad = 2,
             Estado = "Disponible",
 CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
        IsActive = true
      },
               // Mesas 5-7: Terraza, Capacidad 4
          new Mesa
 {
               Numero = 5,
    Zona = "Terraza",
     Capacidad = 4,
     Estado = "Disponible",
             CreatedAt = DateTime.Now,
   UpdatedAt = DateTime.Now,
        IsActive = true
    },
   new Mesa
    {
        Numero = 6,
         Zona = "Terraza",
 Capacidad = 4,
                Estado = "Disponible",
         CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
  IsActive = true
           },
    new Mesa
           {
             Numero = 7,
    Zona = "Terraza",
Capacidad = 4,
         Estado = "Disponible",
     CreatedAt = DateTime.Now,
  UpdatedAt = DateTime.Now,
         IsActive = true
       },
          // Mesas 8-10: VIP, Capacidad 6
      new Mesa
       {
            Numero = 8,
            Zona = "VIP",
  Capacidad = 6,
  Estado = "Disponible",
      CreatedAt = DateTime.Now,
             UpdatedAt = DateTime.Now,
         IsActive = true
        },
      new Mesa
          {
               Numero = 9,
   Zona = "VIP",
     Capacidad = 6,
      Estado = "Disponible",
        CreatedAt = DateTime.Now,
           UpdatedAt = DateTime.Now,
    IsActive = true
    },
          new Mesa
        {
         Numero = 10,
  Zona = "VIP",
     Capacidad = 6,
       Estado = "Disponible",
           CreatedAt = DateTime.Now,
          UpdatedAt = DateTime.Now,
   IsActive = true
         }
    };

         context.Mesas.AddRange(mesas);
        await context.SaveChangesAsync();

     Console.WriteLine($"? {mesas.Count} mesas creadas correctamente.");
                Console.WriteLine("  - Interior (1-4): Capacidad 2");
        Console.WriteLine("  - Terraza (5-7): Capacidad 4");
      Console.WriteLine("  - VIP (8-10): Capacidad 6");
     }
       catch (Exception ex)
            {
   throw new Exception("Error al crear mesas", ex);
      }
   }

        private static async Task SeedClientesAsync(RestaurantDbContext context)
        {
      try
         {
             var clientes = new List<Cliente>
                {
   new Cliente
      {
       Nombre = "Juan Garcia",
     Email = "juan.garcia@mail.com",
      Telefono = "+51987654321",
            Observaciones = "Cliente frecuente",
          CreatedAt = DateTime.Now,
  UpdatedAt = DateTime.Now,
     IsActive = true
     },
     new Cliente
     {
          Nombre = "Maria Lopez",
          Email = "maria.lopez@mail.com",
           Telefono = "+51987654322",
       Observaciones = "Prefiere zona de terraza",
   CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
        IsActive = true
    },
   new Cliente
         {
         Nombre = "Carlos Rodriguez",
   Email = "carlos.rodriguez@mail.com",
             Telefono = "+51987654323",
         Observaciones = "Cliente VIP",
     CreatedAt = DateTime.Now,
          UpdatedAt = DateTime.Now,
           IsActive = true
           },
    new Cliente
          {
          Nombre = "Ana Martinez",
     Email = "ana.martinez@mail.com",
        Telefono = "+51987654324",
   Observaciones = "Celebraciones familiares",
   CreatedAt = DateTime.Now,
     UpdatedAt = DateTime.Now,
             IsActive = true
     },
        new Cliente
         {
          Nombre = "Pedro Sanchez",
  Email = "pedro.sanchez@mail.com",
        Telefono = "+51987654325",
            Observaciones = "Reservas corporativas",
     CreatedAt = DateTime.Now,
           UpdatedAt = DateTime.Now,
       IsActive = true
                    }
          };

                context.Clientes.AddRange(clientes);
                await context.SaveChangesAsync();

                Console.WriteLine($"? {clientes.Count} clientes creados correctamente.");
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear clientes", ex);
            }
        }

   /// <summary>
      /// Hashea una contraseña usando SHA256
        /// NOTA: Para producción, usar BCrypt.Net-Next o similar
     /// Este es un método simple para demostración
        /// </summary>
        private static string HashPassword(string password)
      {
  if (string.IsNullOrEmpty(password))
     throw new ArgumentNullException(nameof(password));

       using (var sha256 = SHA256.Create())
      {
       var bytes = Encoding.UTF8.GetBytes(password);
      var hash = sha256.ComputeHash(bytes);
       return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Verifica una contraseña contra un hash
        /// NOTA: Para producción, usar BCrypt.Net-Next o similar
  /// </summary>
        public static bool VerifyPassword(string password, string hash)
      {
            var hashOfInput = HashPassword(password);
  return hashOfInput == hash;
        }
    }
}
