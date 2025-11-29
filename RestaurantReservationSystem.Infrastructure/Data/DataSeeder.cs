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

        // 6. Seed Reservas (después de tener clientes, mesas y usuarios)
        if (!context.Reservas.Any())
   {
       await SeedReservasAsync(context);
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

    Console.WriteLine($"✓ {roles.Count} roles creados correctamente.");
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
 var rolCocinero = context.Roles.FirstOrDefault(r => r.Nombre == "Cocinero")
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
        },
      new Usuario
      {
         NombreUsuario = "maria.mesero",
           NombreCompleto = "Maria Lopez",
         Email = "maria@restaurant.com",
  PasswordHash = HashPassword("Maria123!"),
         Telefono = "+51999000003",
          RolId = rolMesero.Id,
      CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
       IsActive = true
       },
        new Usuario
       {
        NombreUsuario = "chef.carlos",
  NombreCompleto = "Carlos Chef",
    Email = "carlos@restaurant.com",
           PasswordHash = HashPassword("Carlos123!"),
      Telefono = "+51999000004",
         RolId = rolCocinero.Id,
              CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
     IsActive = true
   }
    };

            context.Usuarios.AddRange(usuarios);
 await context.SaveChangesAsync();

   Console.WriteLine($"✓ {usuarios.Count} usuarios creados correctamente.");
 Console.WriteLine("  Credenciales por defecto:");
   Console.WriteLine("  - admin@restaurant.com / Admin123!");
  Console.WriteLine("  - juan@restaurant.com / Juan123!");
     Console.WriteLine("  - maria@restaurant.com / Maria123!");
       Console.WriteLine("  - carlos@restaurant.com / Carlos123!");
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
         Dia = DayOfWeek.Monday,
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
                Dia = DayOfWeek.Tuesday,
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
                Dia = DayOfWeek.Wednesday,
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
                Dia = DayOfWeek.Thursday,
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
    Dia = DayOfWeek.Friday,
      HoraApertura = new TimeSpan(12, 0, 0),
   HoraCierre = new TimeSpan(23, 0, 0),
   CapacidadMaxima = 60,
    CreatedAt = DateTime.Now,
              UpdatedAt = DateTime.Now,
      IsActive = true
      },
            // Sábado
   new Horario
            {
     Dia = DayOfWeek.Saturday,
          HoraApertura = new TimeSpan(12, 0, 0),
       HoraCierre = new TimeSpan(23, 59, 0),
     CapacidadMaxima = 60,
      CreatedAt = DateTime.Now,
    UpdatedAt = DateTime.Now,
                IsActive = true
        },
            // Domingo
  new Horario
        {
 Dia = DayOfWeek.Sunday,
      HoraApertura = new TimeSpan(12, 0, 0),
            HoraCierre = new TimeSpan(22, 0, 0),
    CapacidadMaxima = 50,
             CreatedAt = DateTime.Now,
      UpdatedAt = DateTime.Now,
   IsActive = true
         }
        };

         context.Horarios.AddRange(horarios);
     await context.SaveChangesAsync();

            Console.WriteLine($"✓ {horarios.Count} horarios creados correctamente.");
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
   // Mesas 1-5: Interior, Capacidad 2
       new Mesa { Numero = 1, Zona = "Interior", Capacidad = 2, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        new Mesa { Numero = 2, Zona = "Interior", Capacidad = 2, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
   new Mesa { Numero = 3, Zona = "Interior", Capacidad = 2, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
     new Mesa { Numero = 4, Zona = "Interior", Capacidad = 2, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
 new Mesa { Numero = 5, Zona = "Interior", Capacidad = 2, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        
    // Mesas 6-10: Interior, Capacidad 4
          new Mesa { Numero = 6, Zona = "Interior", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
    new Mesa { Numero = 7, Zona = "Interior", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
           new Mesa { Numero = 8, Zona = "Interior", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        new Mesa { Numero = 9, Zona = "Interior", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
   new Mesa { Numero = 10, Zona = "Interior", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
          
             // Mesas 11-15: Terraza, Capacidad 4
      new Mesa { Numero = 11, Zona = "Terraza", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        new Mesa { Numero = 12, Zona = "Terraza", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
   new Mesa { Numero = 13, Zona = "Terraza", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
          new Mesa { Numero = 14, Zona = "Terraza", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
       new Mesa { Numero = 15, Zona = "Terraza", Capacidad = 4, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
 
        // Mesas 16-18: Terraza, Capacidad 6
 new Mesa { Numero = 16, Zona = "Terraza", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
         new Mesa { Numero = 17, Zona = "Terraza", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
  new Mesa { Numero = 18, Zona = "Terraza", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
                
    // Mesas 19-22: VIP, Capacidad 6
      new Mesa { Numero = 19, Zona = "VIP", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
  new Mesa { Numero = 20, Zona = "VIP", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
    new Mesa { Numero = 21, Zona = "VIP", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
      new Mesa { Numero = 22, Zona = "VIP", Capacidad = 6, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        
    // Mesas 23-25: VIP, Capacidad 8
         new Mesa { Numero = 23, Zona = "VIP", Capacidad = 8, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
   new Mesa { Numero = 24, Zona = "VIP", Capacidad = 8, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
         new Mesa { Numero = 25, Zona = "VIP", Capacidad = 8, Estado = "Disponible", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true }
    };

      context.Mesas.AddRange(mesas);
        await context.SaveChangesAsync();

     Console.WriteLine($"✓ {mesas.Count} mesas creadas correctamente.");
   Console.WriteLine("  - Interior (1-10): 5 mesas de 2 personas, 5 mesas de 4 personas");
        Console.WriteLine("  - Terraza (11-18): 5 mesas de 4 personas, 3 mesas de 6 personas");
      Console.WriteLine("  - VIP (19-25): 4 mesas de 6 personas, 3 mesas de 8 personas");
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
   new Cliente { Nombre = "Juan García", Email = "juan.garcia@mail.com", Telefono = "+51987654321", Observaciones = "Cliente frecuente, prefiere mesas cerca de ventana", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
     new Cliente { Nombre = "María López", Email = "maria.lopez@mail.com", Telefono = "+51987654322", Observaciones = "Prefiere zona de terraza", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
   new Cliente { Nombre = "Carlos Rodríguez", Email = "carlos.rodriguez@mail.com", Telefono = "+51987654323", Observaciones = "Cliente VIP, reservas corporativas", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
     new Cliente { Nombre = "Ana Martínez", Email = "ana.martinez@mail.com", Telefono = "+51987654324", Observaciones = "Celebraciones familiares", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
    new Cliente { Nombre = "Pedro Sánchez", Email = "pedro.sanchez@mail.com", Telefono = "+51987654325", Observaciones = "Reservas corporativas", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
       new Cliente { Nombre = "Laura Fernández", Email = "laura.fernandez@mail.com", Telefono = "+51987654326", Observaciones = "Alergica a mariscos", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
          new Cliente { Nombre = "Diego Torres", Email = "diego.torres@mail.com", Telefono = "+51987654327", Observaciones = "Prefiere mesas tranquilas", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        new Cliente { Nombre = "Carmen Ruiz", Email = "carmen.ruiz@mail.com", Telefono = "+51987654328", Observaciones = "Cliente VIP", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
      new Cliente { Nombre = "Roberto Jiménez", Email = "roberto.jimenez@mail.com", Telefono = "+51987654329", Observaciones = "Reservas de grupo", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
        new Cliente { Nombre = "Isabel Moreno", Email = "isabel.moreno@mail.com", Telefono = "+51987654330", Observaciones = "Vegetariana", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
new Cliente { Nombre = "Fernando Castro", Email = "fernando.castro@mail.com", Telefono = "+51987654331", Observaciones = "Aniversarios", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
                    new Cliente { Nombre = "Patricia Ramírez", Email = "patricia.ramirez@mail.com", Telefono = "+51987654332", Observaciones = "Cliente frecuente", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
     new Cliente { Nombre = "Miguel Vargas", Email = "miguel.vargas@mail.com", Telefono = "+51987654333", Observaciones = "Cenas de negocios", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
  new Cliente { Nombre = "Sofía Herrera", Email = "sofia.herrera@mail.com", Telefono = "+51987654334", Observaciones = "Cumpleaños infantiles", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true },
             new Cliente { Nombre = "Andrés Mendoza", Email = "andres.mendoza@mail.com", Telefono = "+51987654335", Observaciones = "Prefiere zona VIP", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now, IsActive = true }
          };

    context.Clientes.AddRange(clientes);
        await context.SaveChangesAsync();

   Console.WriteLine($"✓ {clientes.Count} clientes creados correctamente.");
  }
            catch (Exception ex)
       {
              throw new Exception("Error al crear clientes", ex);
            }
        }

  private static async Task SeedReservasAsync(RestaurantDbContext context)
        {
  try
            {
           var clientes = context.Clientes.ToList();
   var mesas = context.Mesas.ToList();
       var usuarios = context.Usuarios.ToList();
      
     if (!clientes.Any() || !mesas.Any() || !usuarios.Any())
  {
    Console.WriteLine("⚠ No se pueden crear reservas: faltan clientes, mesas o usuarios");
    return;
             }

        var random = new Random(42); // Seed fijo para resultados consistentes
  var reservas = new List<Reserva>();
  var hoy = DateTime.Today;

         // Generar reservas para los últimos 30 días y próximos 15 días
           for (int diasAtras = 30; diasAtras >= -15; diasAtras--)
                {
    var fecha = hoy.AddDays(-diasAtras);
           
   // Días pasados: 3-8 reservas por día
    // Días futuros: 2-5 reservas por día
         int numReservas = diasAtras >= 0 
            ? random.Next(3, 9) 
            : random.Next(2, 6);

       for (int i = 0; i < numReservas; i++)
         {
    var cliente = clientes[random.Next(clientes.Count)];
               var mesa = mesas[random.Next(mesas.Count)];
     var usuario = usuarios[random.Next(usuarios.Count)];

             // Horas de reserva: 12:00 a 22:00
             var hora = new TimeSpan(random.Next(12, 23), random.Next(0, 60), 0);
  
            // Número de personas basado en capacidad de mesa
      int maxPersonas = Math.Min(mesa.Capacidad, mesa.Capacidad);
            int numPersonas = random.Next(Math.Max(1, mesa.Capacidad / 2), maxPersonas + 1);

           // Estado: pasadas mayormente completadas o canceladas, futuras confirmadas
         string estado;
     if (diasAtras > 0)
               {
                 int estadoRand = random.Next(100);
             if (estadoRand < 70) estado = "Completada";
         else if (estadoRand < 90) estado = "Confirmada";
     else estado = "Cancelada";
    }
         else if (diasAtras == 0)
      {
         estado = "Confirmada";
             }
            else
         {
       int estadoRand = random.Next(100);
 if (estadoRand < 85) estado = "Confirmada";
  else estado = "Cancelada";
         }

 var observaciones = new[]
               {
  "Sin observaciones",
         "Celebración de cumpleaños",
            "Cena de negocios",
         "Aniversario",
   "Reunión familiar",
          "Evento corporativo",
   "Cita romántica",
            null,
       null,
        null
             };

    reservas.Add(new Reserva
             {
              ClienteId = cliente.Id,
                MesaId = mesa.Id,
          UsuarioId = usuario.Id,
         FechaReserva = fecha,
       HoraReserva = hora,
  NumeroPersonas = numPersonas,
       Estado = estado,
             Observaciones = observaciones[random.Next(observaciones.Length)],
          CreatedAt = fecha.AddDays(-1),
     UpdatedAt = DateTime.Now,
             IsActive = true
    });
  }
   }

                context.Reservas.AddRange(reservas);
     await context.SaveChangesAsync();

        var porEstado = reservas.GroupBy(r => r.Estado)
          .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
         .ToList();

        Console.WriteLine($"✓ {reservas.Count} reservas creadas correctamente.");
  Console.WriteLine("  Distribución por estado:");
     foreach (var item in porEstado)
         {
      Console.WriteLine($"    - {item.Estado}: {item.Cantidad}");
    }
       }
            catch (Exception ex)
 {
         throw new Exception("Error al crear reservas", ex);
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
