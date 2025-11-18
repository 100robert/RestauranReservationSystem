// NOTA: Este archivo está preparado para .NET Core / .NET 5+ / ASP.NET Core
// Actualmente el proyecto usa .NET Framework 4.7.2, así que este archivo
// no se compilará hasta que se migre el proyecto.
// 
// Para usarlo en el futuro:
// 1. Migrar proyecto a .NET 6/7/8
// 2. Instalar: Microsoft.Extensions.DependencyInjection
// 3. Instalar: Microsoft.EntityFrameworkCore.SqlServer
// 4. Renombrar este archivo quitando el ".NetCore" del nombre
// 5. Eliminar el archivo DependencyInjection.cs anterior

#if NETCOREAPP || NET5_0_OR_GREATER

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantReservationSystem.Domain.Repositories;
using RestaurantReservationSystem.Infrastructure.Persistence;
using RestaurantReservationSystem.Infrastructure.Persistence.Repositories;

namespace RestaurantReservationSystem.Infrastructure
{
    public static class DependencyInjectionNetCore
  {
        /// <summary>
   /// Extensión para registrar servicios de Infrastructure en el contenedor de DI
        /// </summary>
        /// <param name="services">Colección de servicios</param>
        /// <param name="configuration">Configuración de la aplicación</param>
        /// <returns>IServiceCollection para encadenamiento</returns>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, 
  IConfiguration configuration)
  {
   // Obtener connection string
   var connectionString = configuration.GetConnectionString("DefaultConnection");

   if (string.IsNullOrEmpty(connectionString))
          {
      connectionString = configuration.GetConnectionString("RestaurantConnection");
            }

     if (string.IsNullOrEmpty(connectionString))
{
   throw new InvalidOperationException(
    "No se encontró la cadena de conexión 'DefaultConnection' o 'RestaurantConnection'");
   }

            // Registrar DbContext
  services.AddDbContext<RestaurantDbContext>(options =>
     options.UseSqlServer(connectionString));

  // Registrar Repositorio Genérico
            // Nota: En .NET Core no se puede registrar directamente Repository<T> genérico
     // Se deben registrar las implementaciones específicas

       // Registrar Repositorios Específicos
services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IMesaRepository, MesaRepository>();
            services.AddScoped<IReservaRepository, ReservaRepository>();
    services.AddScoped<IHorarioRepository, HorarioRepository>();
         services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            // Registrar Unit of Work
      services.AddScoped<IUnitOfWork, UnitOfWork>();

       return services;
        }

        /// <summary>
  /// Sobrecarga que acepta connection string directamente
 /// </summary>
     public static IServiceCollection AddInfrastructure(
       this IServiceCollection services,
            string connectionString)
     {
  if (string.IsNullOrEmpty(connectionString))
 throw new ArgumentNullException(nameof(connectionString));

     // Registrar DbContext
      services.AddDbContext<RestaurantDbContext>(options =>
      options.UseSqlServer(connectionString));

   // Registrar Repositorios
     services.AddScoped<IClienteRepository, ClienteRepository>();
   services.AddScoped<IMesaRepository, MesaRepository>();
            services.AddScoped<IReservaRepository, ReservaRepository>();
            services.AddScoped<IHorarioRepository, HorarioRepository>();
       services.AddScoped<IUsuarioRepository, UsuarioRepository>();

       // Registrar Unit of Work
   services.AddScoped<IUnitOfWork, UnitOfWork>();

          return services;
        }
    }
}

#endif
