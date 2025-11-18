using System;
using System.Threading.Tasks;
using RestaurantReservationSystem.Infrastructure.Data;
using RestaurantReservationSystem.Infrastructure.Persistence;

namespace RestaurantReservationSystem.Infrastructure
{
    /// <summary>
    /// Clase auxiliar para ejecutar el seeding de datos
    /// Puede ser llamada desde Program.cs, Global.asax o una aplicación console
    /// </summary>
    public static class DatabaseInitializer
    {
        /// <summary>
   /// Inicializa la base de datos con datos de prueba
        /// </summary>
    public static async Task InitializeDatabaseAsync()
        {
       try
  {
     Console.WriteLine("===========================================");
    Console.WriteLine("Inicializando base de datos...");
     Console.WriteLine("===========================================");

       using (var context = new RestaurantDbContext())
        {
    // Asegurar que la base de datos existe
                 if (!context.Database.Exists())
         {
   Console.WriteLine("Creando base de datos...");
        context.Database.Create();
              Console.WriteLine("? Base de datos creada.");
              }
                    else
         {
   Console.WriteLine("? Base de datos ya existe.");
     }

  // Ejecutar seeding
             await DataSeeder.SeedDataAsync(context);
      }

    Console.WriteLine("===========================================");
        Console.WriteLine("? Inicialización completada exitosamente");
      Console.WriteLine("===========================================");
            }
            catch (Exception ex)
            {
        Console.WriteLine("===========================================");
     Console.WriteLine("? Error durante la inicialización:");
     Console.WriteLine(ex.Message);
Console.WriteLine("===========================================");
      throw;
}
   }

    /// <summary>
        /// Elimina y recrea la base de datos con datos de prueba
     /// ?? CUIDADO: Elimina todos los datos existentes
        /// </summary>
        public static async Task RecreateDatabaseAsync()
        {
  try
   {
            Console.WriteLine("===========================================");
         Console.WriteLine("?? RECREANDO BASE DE DATOS (eliminará todos los datos)");
          Console.WriteLine("===========================================");

           using (var context = new RestaurantDbContext())
        {
     // Eliminar base de datos si existe
         if (context.Database.Exists())
         {
      Console.WriteLine("Eliminando base de datos existente...");
   context.Database.Delete();
         Console.WriteLine("? Base de datos eliminada.");
       }

         // Crear nueva base de datos
        Console.WriteLine("Creando nueva base de datos...");
           context.Database.Create();
          Console.WriteLine("? Base de datos creada.");

  // Ejecutar seeding
            await DataSeeder.SeedDataAsync(context);
  }

                Console.WriteLine("===========================================");
             Console.WriteLine("? Base de datos recreada exitosamente");
       Console.WriteLine("===========================================");
            }
            catch (Exception ex)
            {
         Console.WriteLine("===========================================");
       Console.WriteLine("? Error durante la recreación:");
                Console.WriteLine(ex.Message);
              Console.WriteLine("===========================================");
     throw;
  }
   }
    }
}
